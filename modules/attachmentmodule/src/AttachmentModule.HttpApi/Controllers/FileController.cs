using AttachmentModule.Attachments;
using BaseModule.Attachments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.VirtualFileSystem;
using Volo.Abp.BlobStoring;

namespace AttachmentModule.Controllers;

[Area(AttachmentModuleRemoteServiceConsts.ModuleName)]
[RemoteService(Name = AttachmentModuleRemoteServiceConsts.RemoteServiceName)]
[Route("api/attachment-module/file")]
public class FileController : AttachmentModuleController
{
    private readonly IAttachmentAppService _attachmentAppService;
    private readonly IBlobContainerFactory _blobContainerFactory;
    private readonly AttachmentOptions _options;
    private readonly AbpAspNetCoreContentOptions _abpAspNetCoreContentOptions;

    public FileController(
        IAttachmentAppService attachmentAppService,
        IBlobContainerFactory blobContainerFactory,
        IOptions<AttachmentOptions> options,
        IOptions<AbpAspNetCoreContentOptions> abpAspNetCoreContentOptions
    )
    {
        _attachmentAppService = attachmentAppService;
        _blobContainerFactory = blobContainerFactory;
        _options = options.Value;
        _abpAspNetCoreContentOptions = abpAspNetCoreContentOptions.Value;
    }

    [HttpGet("settings/{attachmentOwner}")]
    public async Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param)
    {
        return await _attachmentAppService.GetSettingsAsync(attachmentOwner, param);
    }

    [HttpGet("{attachmentOwner}/{ownerId}")]
    [HttpGet("{attachmentOwner}/{ownerId}.{extension}")]
    public async Task<IActionResult> Get(string attachmentOwner, string ownerId)
    {
        var file = await _attachmentAppService.GetFileAsync(ownerId, attachmentOwner);
        if (file == null)
            return NotFound();

        HttpContext.Response.Headers.CacheControl = $"public, max-age={60 * 60 * 24}";

        if (file.Path.StartsWith("https://"))
            return Redirect(file.Path);

        var definition = _options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        //try get watermarked file first
        var blobContainer = _blobContainerFactory.Create(file.AttachmentOwner + "/" + AttachmentExtensions.Watermark_folder_name);
        if (!await blobContainer.ExistsAsync(file.BlobId))
            blobContainer = _blobContainerFactory.Create(file.AttachmentOwner);

        var blob = await blobContainer.GetOrNullAsync(file.BlobId);
        if (blob == null)
            return NotFound();

        return File(blob, file.ContentType);
    }

    [HttpGet("list/{ownerId}")]
    public async Task<List<AttachmentDto>> GetListFilesAsync(string ownerId, string[] attachmentOwners)
    {
        return await _attachmentAppService.GetListFilesAsync(ownerId, attachmentOwners);
    }

    [HttpGet("{attachmentOwner}/{id:guid}")]
    [HttpGet("{attachmentOwner}/{id:guid}.{extension}")]
    public async Task<IActionResult> Get(Guid id, string attachmentOwner)
    {
        var file = await _attachmentAppService.GetFileByIdAsync(id, attachmentOwner);
        if (file == null)
            return NotFound();

        HttpContext.Response.Headers.CacheControl = $"public, max-age={60 * 60 * 24}";

        if (file.Path.StartsWith("https://"))
            return Redirect(file.Path);

        var definition = _options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        //try get watermarked file first
        var blobContainer = _blobContainerFactory.Create(file.AttachmentOwner + "/" + AttachmentExtensions.Watermark_folder_name);
        if (!await blobContainer.ExistsAsync(file.BlobId))
            blobContainer = _blobContainerFactory.Create(file.AttachmentOwner);

        var blob = await blobContainer.GetOrNullAsync(file.BlobId);
        if (blob == null)
            return NotFound();

        return File(blob, file.ContentType);
    }

    [HttpGet("blob/{attachmentOwner}/{blobId}")]
    public async Task<IActionResult> GetBlob(string attachmentOwner, [Required] string blobId)
    {
        var definition = _options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        //try get watermarked file first
        var blobContainer = _blobContainerFactory.Create(attachmentOwner + "/" + AttachmentExtensions.Watermark_folder_name);
        if (!await blobContainer.ExistsAsync(blobId))
            blobContainer = _blobContainerFactory.Create(attachmentOwner);

        var blob = await blobContainer.GetOrNullAsync(blobId);
        if (blob == null)
            return NotFound();

        if (!_abpAspNetCoreContentOptions.ContentTypeMaps.TryGetValue(Path.GetExtension(blobId).ToLower(), out string contentType))
            contentType = "application/octet-stream"; // Default content type if not found

        HttpContext.Response.Headers.CacheControl = $"public, max-age={60 * 60 * 24}";

        return File(blob, contentType);
    }

    [HttpGet("default.{extension}")]
    public async Task<IActionResult> Default(string extension)
    {
        if (extension.IsNullOrWhiteSpace())
            return NotFound();

        using var tenantDispose = CurrentTenant.Change(null);

        var blobContainer = _blobContainerFactory.Create("extension_preview");

        var blob = await blobContainer.GetOrNullAsync($"{extension.Replace(".", string.Empty)}.png");
        blob ??= await blobContainer.GetOrNullAsync("default.png");

        HttpContext.Response.Headers.CacheControl = $"public, max-age={60 * 60 * 24}";
        return File(blob, "image/png");
    }

    [HttpPost]
    public async Task<AttachmentDto> UploadAsync(UploadFile uploadFile)
    {
        return await _attachmentAppService.UploadAsync(uploadFile);
    }

    [HttpDelete("{attachmentOwner}/{id:guid}")]
    public async Task<bool> DeleteAsync(Guid id, string attachmentOwner)
    {
        return await _attachmentAppService.DeleteAsync(id, attachmentOwner);
    }
}
