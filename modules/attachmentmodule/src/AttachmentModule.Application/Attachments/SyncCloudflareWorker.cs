using AttachmentModule.Attachments.Cloudflare;
using Hangfire;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.BackgroundWorkers.Hangfire;
using Volo.Abp.MultiTenancy;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Settings;
using Volo.Abp.Uow;

namespace AttachmentModule.Attachments;

public class SyncCloudflareWorker : HangfireBackgroundWorkerBase
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly CloudflareManager _cloudflareManager;
    private readonly ISettingProvider _settingProvider;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantStore _tenantStore;
    private readonly IObjectMapper _objectMapper;

    public SyncCloudflareWorker(
        IAttachmentRepository attachmentRepository,
        CloudflareManager cloudflareManager,
        ISettingProvider settingProvider,
        ICurrentTenant currentTenant,
        ITenantStore tenantStore,
        IObjectMapper objectMapper)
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
    }

    public override async Task DoWorkAsync(CancellationToken cancellationToken = default)
    {
        var tenants = (await _tenantStore.GetListAsync()).Select(x => (x?.Id, x.Name)).ToList();

        tenants.Insert(0, (null, null));

        foreach (var (Id, Name) in tenants)
        {
            await DoAsync(Id, Name, cancellationToken);
        }
    }

    private async Task DoAsync(Guid? tenantId, string tenantName, CancellationToken cancellationToken = default)
    {
        using (var tenantDispose = _currentTenant.Change(tenantId, tenantName))
        {
            if (!await _settingProvider.IsTrueAsync(name: AttachmentSettings.Cloudflare.IsEnabled))
                return;

            var hasMore = false;

            using (var uow = LazyServiceProvider.LazyGetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true, isTransactional: true))
            {
                Logger.LogInformation($"{nameof(SyncCloudflareWorker)} start sync for{(tenantId.HasValue ? " Tenant: " + tenantName : "Host")}, Id: {tenantId}.");

                Expression<Func<Attachment, bool>> predicate = x => x.AttachmentType == AttachmentType.Photo && x.CdnPath == null;

                //1200 requests per 5 minute

                var images = await _attachmentRepository.GetPagedListAsync(predicate,
                    maxResultCount: 1000,
                    cancellationToken: cancellationToken);

                if (images.Count == 0)
                    return;

                //TODO: try to handle it parallel
                foreach (var image in images)
                    await _cloudflareManager.UploadImageToCDNAsync(_objectMapper.Map<Attachment, AttachmentEto>(image), ignoreError: true);

                Logger.LogInformation($"{nameof(SyncCloudflareWorker)} finished sync {images.Count} for{(tenantId.HasValue ? " Tenant: " + tenantName : "Host")}, Id: {tenantId}.");

                hasMore = await _attachmentRepository.AnyAsync(predicate, cancellationToken: cancellationToken);

                await uow.SaveChangesAsync(cancellationToken);
                await uow.CompleteAsync(cancellationToken);
            }

            if (hasMore)
            {
                //1200 requests per 5 minute

                await Task.Delay(TimeSpan.FromMinutes(6), cancellationToken);

                await DoAsync(tenantId, tenantName, cancellationToken);
            }
        }
    }
}
