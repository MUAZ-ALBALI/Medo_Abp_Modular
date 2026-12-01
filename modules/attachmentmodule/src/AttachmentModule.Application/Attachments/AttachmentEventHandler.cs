using AttachmentModule.Attachments.Cloudflare;
using BaseModule.Attachments;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.BlobStoring;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace AttachmentModule.Attachments;

public class AttachmentEventHandler :
    ILocalEventHandler<EntityChangedEventData<Attachment>>,
    IDistributedEventHandler<EntityCreatedEto<AttachmentEto>>,
    IDistributedEventHandler<EntityDeletedEto<AttachmentEto>>,
    IDistributedEventHandler<AttachmentReProcessedEto>,
    ITransientDependency
{
    private readonly IAttachmentAppService _attachmentAppService;
    private readonly IBlobContainerFactory _blobContainerFactory;
    private readonly CloudflareManager _cloudflareManager;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDistributedCache<List<Attachment>> _listAttachmentCache;
    private readonly IDistributedCache<Attachment> _singleAttachmentCache;
    private readonly AttachmentOptions _options;

    public AttachmentEventHandler(
        IAttachmentAppService attachmentAppService,
        IBlobContainerFactory blobContainerFactory,
        CloudflareManager cloudflareManager,
        ICurrentTenant currentTenant,
        IDistributedCache<List<Attachment>> listAttachmentCache,
        IDistributedCache<Attachment> singleAttachmentCache,
        IOptions<AttachmentOptions> options)
    {
        _attachmentAppService = attachmentAppService;
        _blobContainerFactory = blobContainerFactory;
        _cloudflareManager = cloudflareManager;
        _currentTenant = currentTenant;
        _listAttachmentCache = listAttachmentCache;
        _singleAttachmentCache = singleAttachmentCache;
        _options = options.Value;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityChangedEventData<Attachment> eventData)
    {
        await _listAttachmentCache.RemoveManyAsync(eventData.Entity.CacheKeys.Where(x => x.Contains("_List")));
        await _singleAttachmentCache.RemoveManyAsync(eventData.Entity.CacheKeys.Where(x => !x.Contains("_List")));
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityCreatedEto<AttachmentEto> eventData)
    {
        var definition = _options.GetDefinition(eventData.Entity.AttachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? _currentTenant.Change(null) : default;

        if (eventData.Entity.AttachmentType == AttachmentType.Photo)
        {
            //Upload Image To CDN
            await _cloudflareManager.UploadImageToCDNAsync(eventData.Entity, ignoreError: true);
        }
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(AttachmentReProcessedEto eventData)
    {
        if (eventData.AttachmentEto.AttachmentType == AttachmentType.Photo)
        {
            //Upload Image To CDN
            await _cloudflareManager.UploadImageToCDNAsync(eventData.AttachmentEto, ignoreError: true);
        }
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityDeletedEto<AttachmentEto> eventData)
    {
        var definition = _options.GetDefinition(eventData.Entity.AttachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? _currentTenant.Change(null) : default;

        var isReletedToOther = await _attachmentAppService.InternalIsReletedToOther(eventData.Entity.BlobId, eventData.Entity.AttachmentOwner);
        if (isReletedToOther)
            return;

        var blobContainer = _blobContainerFactory.Create(eventData.Entity.AttachmentOwner);
        await blobContainer.DeleteAsync(eventData.Entity.BlobId);

        if (eventData.Entity.AttachmentType == AttachmentType.Photo)
            await blobContainer.DeleteAsync($"{AttachmentExtensions.Watermark_folder_name}/{eventData.Entity.BlobId}");

        await _cloudflareManager.DeleteImageFromCDNAsync(eventData.Entity);
    }
}