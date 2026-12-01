using BaseModule.Attachments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace AttachmentModule.Attachments;

public interface IAttachmentAppService : IApplicationService
{
    Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param);

    Task<AttachmentDto> UploadAsync(UploadFile uploadFile);

    Task<bool> DeleteAsync(Guid id, string attachmentOwner);

    Task<bool> DeleteAsync(string ownerId, string attachmentOwner);

    Task<bool> DeleteByBlobIdAsync(string attachmentOwner, string blobId);

    Task<AttachmentDto> GetFileByIdAsync(Guid id, string attachmentOwner);

    Task<AttachmentDto> GetFileAsync(string ownerId, string attachmentOwner);

    Task<List<AttachmentDto>> GetListFilesAsync(string ownerId, string[] attachmentOwners);

    Task<bool> InternalIsReletedToOther(string blobId, string attachmentOwner);

    Task InternalCloneToAsync(string ownerId, string[] attachmentOwners, string toOwnerId);
}
