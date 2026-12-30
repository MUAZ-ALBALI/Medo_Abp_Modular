using AttachmentModule.Attachments.Cloudflare;
using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.BackgroundWorkers.Hangfire;
using Volo.Abp.ExceptionHandling;
using Volo.Abp.MultiTenancy;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Settings;
using Volo.Abp.Uow;

namespace AttachmentModule.Attachments;

public class SyncCloudflareWorker : HangfireBackgroundWorkerBase
{
    //Cloudflare allows 1200 requests per 5 minutes, so we stay below it and wait a bit longer than the window
    private const int MaxUploadsPerWindow = 1000;
    private static readonly TimeSpan RateLimitDelay = TimeSpan.FromMinutes(6);
    private const int MaxParallelUploads = 5;

    private readonly IAttachmentRepository _attachmentRepository;
    private readonly CloudflareManager _cloudflareManager;
    private readonly ISettingProvider _settingProvider;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantStore _tenantStore;
    private readonly IObjectMapper _objectMapper;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public SyncCloudflareWorker(
        IAttachmentRepository attachmentRepository,
        CloudflareManager cloudflareManager,
        ISettingProvider settingProvider,
        ICurrentTenant currentTenant,
        ITenantStore tenantStore,
        IObjectMapper objectMapper,
        IUnitOfWorkManager unitOfWorkManager)
    {
        Queue = "attachments";
        CronExpression = Cron.Daily(1);
        RecurringJobId = nameof(SyncCloudflareWorker);

        _attachmentRepository = attachmentRepository;
        _cloudflareManager = cloudflareManager;
        _settingProvider = settingProvider;
        _currentTenant = currentTenant;
        _tenantStore = tenantStore;
        _objectMapper = objectMapper;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public override async Task DoWorkAsync(CancellationToken cancellationToken = default)
    {
        var tenants = (await _tenantStore.GetListAsync()).Select(x => (x?.Id, x.Name)).ToList();

        tenants.Insert(0, (null, null));

        //shared by all tenants, because they may use the same Cloudflare account
        var budget = new UploadBudget(MaxUploadsPerWindow);

        foreach (var (Id, Name) in tenants)
        {
            await DoAsync(Id, Name, budget, cancellationToken);
        }
    }

    private async Task DoAsync(Guid? tenantId, string tenantName, UploadBudget budget, CancellationToken cancellationToken)
    {
        using (_currentTenant.Change(tenantId, tenantName))
        {
            if (!await _settingProvider.IsTrueAsync(name: AttachmentSettings.Cloudflare.IsEnabled))
                return;

            var target = tenantId.HasValue ? $"Tenant: {tenantName}, Id: {tenantId}" : "Host";

            Logger.LogInformation("SyncCloudflareWorker start sync for {Target}.", target);

            while (true)
            {
                if (budget.Remaining == 0)
                {
                    await Task.Delay(RateLimitDelay, cancellationToken);
                    budget.Remaining = MaxUploadsPerWindow;
                }

                var batchSize = budget.Remaining;

                var images = await _attachmentRepository.GetPagedListAsync(x => x.AttachmentType == AttachmentType.Photo && x.CdnPath == null,
                    maxResultCount: batchSize,
                    cancellationToken: cancellationToken);
                if (images.Count == 0)
                    return;

                budget.Remaining -= images.Count;

                var uploadedCount = await UploadImagesAsync(images, cancellationToken);

                Logger.LogInformation("SyncCloudflareWorker synced {UploadedCount} of {Count} images for {Target}.", uploadedCount, images.Count, target);

                //Everything was tried once, the failed images will be retried in the next run
                if (images.Count < batchSize)
                    return;

                //Failed images are returned again by the query, so stop instead of retrying them forever
                if (uploadedCount == 0)
                {
                    Logger.LogWarning("SyncCloudflareWorker stopped for {Target}, because all images of the last batch failed.", target);
                    return;
                }
            }
        }
    }

    private async Task<int> UploadImagesAsync(List<Attachment> images, CancellationToken cancellationToken)
    {
        var uploadedCount = 0;

        await Parallel.ForEachAsync(
            images,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = MaxParallelUploads,
                CancellationToken = cancellationToken
            },
            async (image, token) =>
            {
                try
                {
                    //DbContext is not thread safe, so every upload needs its own unit of work.
                    //It is not transactional, to not keep a transaction open while waiting for Cloudflare.
                    using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: false))
                    {
                        var response = await _cloudflareManager.UploadImageToCDNAsync(_objectMapper.Map<Attachment, AttachmentEto>(image));

                        await uow.CompleteAsync(token);

                        if (response != null)
                            Interlocked.Increment(ref uploadedCount);
                    }
                }
                catch (Exception ex) when (!token.IsCancellationRequested)
                {
                    //One failed image should not stop the others
                    Logger.LogError(ex, "SyncCloudflareWorker failed to upload AttachmentId: {AttachmentId}. {Details}", image.Id, (ex as IHasErrorDetails)?.Details);
                }
            });

        return uploadedCount;
    }

    private sealed class UploadBudget(int remaining)
    {
        public int Remaining { get; set; } = remaining;
    }
}
