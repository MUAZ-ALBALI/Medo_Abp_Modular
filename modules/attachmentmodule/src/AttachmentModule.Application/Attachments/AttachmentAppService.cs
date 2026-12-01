using BaseModule.Attachments;
using Core.EntityTypeDefinition;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;

namespace AttachmentModule.Attachments;

public class AttachmentAppService : AttachmentModuleAppService, IAttachmentAppService
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IEntityTypeDefinitionStore<AttachmentOptions> _attachmentOptionsStore;
    private readonly AttachmentManager _attachmentManager;

    public AttachmentAppService(IAttachmentRepository attachmentRepository,
        IEntityTypeDefinitionStore<AttachmentOptions> attachmentOptionsStore,
        AttachmentManager attachmentManager)
    {
        _attachmentRepository = attachmentRepository;
        _attachmentOptionsStore = attachmentOptionsStore;
        _attachmentManager = attachmentManager;
    }

    public virtual async Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param)
    {
        return await _attachmentManager.GetSettingsAsync(attachmentOwner, param);
    }

    public virtual async Task<AttachmentDto> UploadAsync(UploadFile uploadFile)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(uploadFile.attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;
        await _attachmentOptionsStore.CheckCreatePoliciesAsync(uploadFile.attachmentOwner);

        if (uploadFile.qqfile is null)
            throw new UserFriendlyException(L["There is no file"]);

        if (string.IsNullOrWhiteSpace(uploadFile.ownerId) || uploadFile.ownerId == "0" || uploadFile.ownerId == Guid.Empty.ToString())
            throw new UserFriendlyException(L["ownerId / attachmentOwner may NOT set"]);

        var fileExtension = Path.GetExtension(uploadFile.qqfile.FileName).ToLower();
        var fileType = AttachmentExtensions.GetAttachmentTypeByFileExtension(fileExtension);

        #region Validation

        var settings = await GetSettingsAsync(uploadFile.attachmentOwner, uploadFile.ownerId);
        var allowedExtensions = settings.AllowedExtensions?.Split(",", StringSplitOptions.RemoveEmptyEntries);

        var attachmentsDBCount = await _attachmentRepository.CountAsync(x => x.OwnerId == uploadFile.ownerId && x.AttachmentOwner == uploadFile.attachmentOwner);
        if (attachmentsDBCount >= settings.ItemLimit)
            throw new UserFriendlyException($"Can't upload more than {settings.ItemLimit} for {uploadFile.attachmentOwner}");

        if (!allowedExtensions.IsNullOrEmpty() && !allowedExtensions.Contains(fileExtension))
            throw new UserFriendlyException($"Allowed extensions for {uploadFile.attachmentOwner} are {string.Join(", ", allowedExtensions)}");

        if (settings.SizeLimit < uploadFile.qqfile.ContentLength)
            throw new UserFriendlyException($"file size for {uploadFile.attachmentOwner} can't be more than {settings.SizeLimit} byte");

        #endregion Validation

        var (blobId, isCompressed) = await _attachmentManager.ProcessFileAsync(fileExtension, fileType, uploadFile.attachmentOwner, settings, uploadFile.qqfile, null, false);

        #region Store in DB

        var created = await _attachmentRepository.InsertAsync(new Attachment(GuidGenerator.Create(), fileType, uploadFile.attachmentOwner, uploadFile.ownerId)
        {
            BlobId = blobId,
            Length = uploadFile.qqfile.ContentLength ?? 0,
            ContentType = uploadFile.qqfile.ContentType,
            FileName = uploadFile.qqfilename.IsNullOrWhiteSpace() ? Path.GetFileNameWithoutExtension(uploadFile.qqfile.FileName) : uploadFile.qqfilename,
            Extension = fileExtension,
            Compressed = isCompressed,
            LastProcess = Clock.Now
        });

        #endregion Store in DB

        return ObjectMapper.Map<Attachment, AttachmentDto>(created);
    }

    public virtual async Task<bool> DeleteAsync(Guid id, string attachmentOwner)
    {
        if (id == Guid.Empty)
            return false;

        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        var attachmentDB = await _attachmentRepository.FindAsync(x => x.Id == id);
        if (attachmentDB == null)
            return false;

        await _attachmentOptionsStore.CheckDeletePoliciesAsync(attachmentOwner);

        await _attachmentRepository.DeleteAsync(x => x.Id == attachmentDB.Id, autoSave: true);

        return true;
    }

    public virtual async Task<bool> DeleteAsync(string ownerId, string attachmentOwner)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;
        await _attachmentOptionsStore.CheckDeletePoliciesAsync(attachmentOwner);

        await _attachmentRepository.DeleteAsync(x => x.OwnerId == ownerId && x.AttachmentOwner == attachmentOwner, autoSave: true);

        return true;
    }

    public virtual async Task<bool> DeleteByBlobIdAsync(string attachmentOwner, string blobId)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;
        await _attachmentOptionsStore.CheckDeletePoliciesAsync(attachmentOwner);

        await _attachmentRepository.DeleteAsync(x => x.BlobId == blobId && x.AttachmentOwner == attachmentOwner, autoSave: true);

        return true;
    }

    public virtual async Task<AttachmentDto> GetFileByIdAsync(Guid id, string attachmentOwner)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;
        await _attachmentOptionsStore.CheckGetPoliciesAsync(attachmentOwner);

        return ObjectMapper.Map<Attachment, AttachmentDto>(await _attachmentRepository.GetFileAsync(id));
    }

    public virtual async Task<AttachmentDto> GetFileAsync(string ownerId, string attachmentOwner)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;
        await _attachmentOptionsStore.CheckGetPoliciesAsync(attachmentOwner);

        return ObjectMapper.Map<Attachment, AttachmentDto>(await _attachmentRepository.GetFileAsync(ownerId, attachmentOwner));
    }

    public virtual async Task<List<AttachmentDto>> GetListFilesAsync(string ownerId, string[] attachmentOwners)
    {
        List<string> storeOnHost = [];
        List<string> others = [];
        foreach (var attachmentOwner in attachmentOwners)
        {
            var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
            await _attachmentOptionsStore.CheckGetPoliciesAsync(attachmentOwner);

            if (definition.StoreOnHost)
                storeOnHost.Add(attachmentOwner);
            else
                others.Add(attachmentOwner);
        }

        List<AttachmentDto> results = [];
        if (storeOnHost.Count > 0)
        {
            using (CurrentTenant.Change(null))
            {
                results.AddRange(ObjectMapper.Map<List<Attachment>, List<AttachmentDto>>(await _attachmentRepository.GetListFilesAsync(ownerId, [.. storeOnHost])));
            }
        }

        if (others.Count > 0)
            results.AddRange(ObjectMapper.Map<List<Attachment>, List<AttachmentDto>>(await _attachmentRepository.GetListFilesAsync(ownerId, [.. others])));

        return results;
    }

    [RemoteService(false)]
    public virtual async Task<bool> InternalIsReletedToOther(string blobId, string attachmentOwner)
    {
        var definition = _attachmentOptionsStore.Options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        return await _attachmentRepository.AnyAsync(x => x.BlobId == blobId && x.AttachmentOwner == attachmentOwner);
    }

    [RemoteService(false)]
    public virtual async Task InternalCloneToAsync(string ownerId, string[] attachmentOwners, string toOwnerId)
    {
        var attachmentsDB = await _attachmentRepository.GetListAsync(x => x.OwnerId == ownerId && attachmentOwners.Contains(x.AttachmentOwner));

        var attachments = attachmentsDB
            .Select(attachment =>
            {
                var attachmentDto = ObjectMapper.Map<Attachment, AttachmentDto>(attachment);
                attachmentDto.Id = Guid.Empty;
                attachmentDto.OwnerId = toOwnerId;
                var newAttachment = ObjectMapper.Map<AttachmentDto, Attachment>(attachmentDto);
                newAttachment.CdnPath = attachment.CdnPath;
                return newAttachment;
            }).ToList();

        await _attachmentRepository.InsertManyAsync(attachments, autoSave: true);
    }
}
