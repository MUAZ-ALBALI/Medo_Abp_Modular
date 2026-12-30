using AttachmentModule.Localization;
using BaseModule.Attachments;
using BaseModule.Notifications;
using BaseModule.Settings;
using Hangfire;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.DistributedLocking;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;
using Volo.Abp.ObjectMapping;
using Volo.Abp.SettingManagement;
using Volo.Abp.Uow;

namespace AttachmentModule.Attachments;

[Queue("attachments")]
public class AttachmentBackgroundJob : AsyncBackgroundJob<AttachmentBackgroundJobArgs>, ITransientDependency
{
    private readonly ICurrentTenant _currentTenant;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly AttachmentManager _attachmentManager;
    private readonly IObjectMapper _objectMapper;
    private readonly ISettingManager _settingManager;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IAbpDistributedLock _distributedLock;
    private readonly IStringLocalizer<AttachmentModuleResource> L;
    private readonly IDistributedEventBus _distributedEventBus;
    private readonly AttachmentOptions _options;
    private const int MaxParallelProcess = 5;

    public AttachmentBackgroundJob(
        ICurrentTenant currentTenant,
        IAttachmentRepository attachmentRepository,
        AttachmentManager attachmentManager,
        IObjectMapper objectMapper,
        ISettingManager settingManager,
        IUnitOfWorkManager unitOfWorkManager,
        IAbpDistributedLock distributedLock,
        IStringLocalizer<AttachmentModuleResource> l,
        IDistributedEventBus distributedEventBus,
        IOptions<AttachmentOptions> options)
    {
        _currentTenant = currentTenant;
        _attachmentRepository = attachmentRepository;
        _attachmentManager = attachmentManager;
        _objectMapper = objectMapper;
        _settingManager = settingManager;
        _unitOfWorkManager = unitOfWorkManager;
        _distributedLock = distributedLock;
        L = l;
        _distributedEventBus = distributedEventBus;
        _options = options.Value;
    }

    public override async Task ExecuteAsync(AttachmentBackgroundJobArgs args)
    {
        var definition = _options.GetDefinition(args.AttachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? _currentTenant.Change(null) : _currentTenant.Change(args.TenantId);

        //ensure that only one job is running for the same attachment owner and tenant at a time
        await using (var handle = await _distributedLock.TryAcquireAsync($"{nameof(AttachmentBackgroundJob)}_{args.AttachmentOwner}_{_currentTenant.Id?.ToString() ?? "Host"}"))
        {
            if (handle != null)
            {
                await DoAsync(args, definition.LocalizationKey);
            }
        }
    }

    private async Task DoAsync(AttachmentBackgroundJobArgs args, string entityLocalizationKey)
    {
        var hasMore = false;
        var idsHasErrors = new ConcurrentBag<Guid>();

        Expression<Func<Attachment, bool>> predicate = x => x.AttachmentOwner == args.AttachmentOwner && !x.LastProcess.HasValue;

        var files = await _attachmentRepository.GetPagedListAsync(predicate,
            maxResultCount: 100);

        Logger.LogInformation(nameof(AttachmentBackgroundJob) + " => ReProcessFilesAsync started to handle {0} files", files.Count);

        await Parallel.ForEachAsync(
            files,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = MaxParallelProcess
            },
            async (file, cancellationToken) =>
            {
                using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {
                    try
                    {
                        await _attachmentManager.ReProcessFilesAsync(_objectMapper.Map<Attachment, AttachmentEto>(file), args.AttachmentsSettings, ignoreError: true);

                        Logger.LogInformation(nameof(AttachmentBackgroundJob) + " => ReProcessFilesAsync handled AttachmentId: {0} successfully", file.Id);
                    }
                    catch (Exception ex)
                    {
                        idsHasErrors.Add(file.Id);

                        Logger.LogError(ex, nameof(AttachmentBackgroundJob) + " => Failed to ReProcessFilesAsync for AttachmentId: {0}", file.Id);
                    }
                    await uow.SaveChangesAsync(cancellationToken);
                    await uow.CompleteAsync(cancellationToken);
                }
            });

        Logger.LogInformation(nameof(AttachmentBackgroundJob) + " => ReProcessFilesAsync handled {0} files", files.Count);

        hasMore = await _attachmentRepository.AnyAsync(predicate);


        if (hasMore)
            await DoAsync(args, entityLocalizationKey);
        else
        {
            using (var tenantDispose = _currentTenant.Change(args.TenantId))
            {
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: _currentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, args.AttachmentOwner), value: null);

                using (CultureHelper.Use(await _settingManager.GetOrNullForUserAsync(BaseModuleSettings.UserDeviceLanguage, userId: args.IdentityUserId)))
                {
                    await _distributedEventBus.PublishAsync(new SendNotificationEto(
                        tenantId: args.TenantId,
                        identityUserId: args.IdentityUserId,
                        title: L["Attachments of type '{0}' have been processed successfully", L[entityLocalizationKey]],
                        body: null,
                        notificationType: AttachmentNotificationType.AttachmentProcessFiles,
                        entityId: args.AttachmentOwner,
                        properties: idsHasErrors.IsEmpty ? [] : new() { { L["Errors"], string.Join(Environment.NewLine, idsHasErrors) } }
                    ));
                }
            }
        }
    }
}
