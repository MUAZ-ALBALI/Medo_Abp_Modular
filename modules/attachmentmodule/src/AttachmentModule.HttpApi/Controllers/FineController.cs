using AttachmentModule.Attachments;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;

namespace AttachmentModule.Controllers;

[Area(AttachmentModuleRemoteServiceConsts.ModuleName)]
[RemoteService(Name = AttachmentModuleRemoteServiceConsts.RemoteServiceName)]
[Route("api/attachment-module/fine")]
public class FineController : AttachmentModuleController
{
    private readonly IAttachmentAppService _attachmentAppService;

    public FineController(IAttachmentAppService attachmentAppService)
    {
        _attachmentAppService = attachmentAppService;
    }

    [IgnoreAntiforgeryToken]
    [HttpPost("upload")]
    public async Task<object> UploadAsync(FineUploadFile uploadFile)
    {
        AttachmentDto attachment;
        try
        {
            attachment = await _attachmentAppService.UploadAsync(uploadFile);
        }
        catch (UserFriendlyException ex)
        {
            return new JsonResult(new { success = false, message = ex.Message });
        }

        return new JsonResult(new
        {
            success = true,
            message = "Success",
            fileName = uploadFile.qqfile.FileName,
            filePath = attachment.Path,
            thumbnailUrl = attachment.AttachmentType == AttachmentType.Photo ? attachment.Path : attachment.PreviewPath,
            fileType = attachment.AttachmentType,
            blobid = attachment.BlobId,
            qqtotalfilesize = uploadFile.qqfile.ContentLength,
            uuid = attachment.Id,
            id = attachment.Id
        });
    }

    [HttpGet("files")]
    public async Task<object> GetFilesAsync(string ownerId, string attachmentOwner)
    {
        if (string.IsNullOrWhiteSpace(ownerId) || ownerId == "0" || ownerId == Guid.Empty.ToString())
            return new JsonResult(new { success = false, message = "ownerId / attachmentOwner may NOT set" });

        var attachmentsDB = await _attachmentAppService.GetListFilesAsync(ownerId, [attachmentOwner]);

        var result = attachmentsDB.Select(file =>
        {
            return new
            {
                id = file.Id,
                fileType = file.AttachmentType,
                filePath = file.Path,
                blobid = file.BlobId,

                size = file.Length,
                name = file.FileName,
                thumbnailUrl = file.AttachmentType == AttachmentType.Photo ? file.Path : file.PreviewPath,
                uuid = file.Id,
                deleteFileEndpoint = $"/api/attachment-module/fine/delete/{file.AttachmentOwner}",
                deleteFileParams = new { file.Id }
            };
        });

        return new JsonResult(result);
    }

    [IgnoreAntiforgeryToken]
    [HttpPost("delete/{attachmentOwner}")]
    public async Task<object> DeleteAsync(Guid id, string attachmentOwner)
    {
        //delete by id not qquuid ==> onSubmitDelete func in js add id to be used instead of the "Guid qquuid" )

        var delete = await _attachmentAppService.DeleteAsync(id, attachmentOwner);
        return new JsonResult(new { success = delete });
    }

    [HttpDelete("blob/{attachmentOwner}/{blobId}")]
    public async Task<IActionResult> DeleteByBlobIdAsync(string attachmentOwner, [Required] string blobId)
    {
        var delete = await _attachmentAppService.DeleteByBlobIdAsync(attachmentOwner, blobId);
        return new JsonResult(new { success = delete });
    }
}
