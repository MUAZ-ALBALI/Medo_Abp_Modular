using AttachmentModule.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace AttachmentModule.Attachments.Cloudflare;

public class CloudflareManager : DomainService
{
    private static RestClient _client;

    private readonly IStringLocalizer<AttachmentModuleResource> L;
    private readonly ISettingProvider _settingProvider;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IBlobContainerFactory _blobContainerFactory;

    public CloudflareManager(IStringLocalizer<AttachmentModuleResource> l,
        ISettingProvider settingProvider,
        IAttachmentRepository attachmentRepository,
        IBlobContainerFactory blobContainerFactory)
    {
        L = l;
        _settingProvider = settingProvider;
        _attachmentRepository = attachmentRepository;
        _blobContainerFactory = blobContainerFactory;
    }

    protected virtual RestClient GetClient()
    {
        _client ??= new RestClient(new RestClientOptions("https://api.cloudflare.com/")
        {
            Timeout = TimeSpan.FromSeconds(30)
        });

        return _client;
    }

    public virtual async Task<CloudflareResponse> UploadImageToCDNAsync(AttachmentEto attachmentEto, bool ignoreError = false)
    {
        if (!await _settingProvider.IsTrueAsync(name: AttachmentSettings.Cloudflare.IsEnabled))
            return null;

        if (attachmentEto.AttachmentType != AttachmentType.Photo)
            return null;

        // Delete the image from CDN if it already exists,
        // ex: when reProcessing an existing image, we want to delete the old one first before uploading the new one.
        if (!attachmentEto.CdnPath.IsNullOrWhiteSpace())
            await DeleteImageFromCDNAsync(attachmentEto);

        var accountId = await _settingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.AccountId);
        var accountHash = await _settingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.AccountHash);
        var apiToken = await _settingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.ApiToken);

        //try get watermarked file first
        var blobContainer = _blobContainerFactory.Create(attachmentEto.AttachmentOwner + "/" + AttachmentExtensions.Watermark_folder_name);
        if (!await blobContainer.ExistsAsync(attachmentEto.BlobId))
            blobContainer = _blobContainerFactory.Create(attachmentEto.AttachmentOwner);

        var request = new RestRequest($"client/v4/accounts/{accountId}/images/v1", Method.Post)
        {
            RequestFormat = DataFormat.Json,
        };

        request.AddHeader("Authorization", $"Bearer {apiToken}");

        //in case we want to store it with custom id to be called by
        //https://developers.cloudflare.com/images/upload-images/upload-custom-path/
        request.AddParameter("id", attachmentEto.BlobId.ToString(), ParameterType.RequestBody);
        request.AddFile("file",
            await blobContainer.GetAllBytesAsync(attachmentEto.BlobId),
            attachmentEto.FileName,
            attachmentEto.ContentType);

        var response = await GetClient().ExecuteAsync<CloudflareResponse>(request);

        if (!response.IsSuccessful && response.Data is null)
        {
            if (ignoreError)
                Logger.LogError($"CloudflareManager Faild to UploadImageToCDN of attachmentId:( {attachmentEto.Id} ) " +
                    $"with error: {(response.Data is null ? response.ErrorMessage : (response.Data.Errors?[0] ?? "").ToString())}");
            else
                throw new UserFriendlyException($"CloudflareManager Faild to UploadImageToCDN", details: $"attachmentId:( {attachmentEto.Id} ) " +
                    $"with error: {(response.Data is null ? response.ErrorMessage : (response.Data.Errors?[0] ?? "").ToString())}");
        }

        // if Success or already exist (error code: 5409)
        if (response.Data.Success || (!response.Data.Errors.IsNullOrEmpty() && response.Data.Errors[0].ToString().Contains("5409")))
        {
            var attachmentDB = await _attachmentRepository.GetAsync(attachmentEto.Id);
            attachmentDB.CdnPath = $"https://imagedelivery.net/{accountHash}/{attachmentEto.BlobId}/public";
            await _attachmentRepository.UpdateAsync(attachmentDB, autoSave: true);
        }
        else
        {
            if (ignoreError)
                Logger.LogError($"CloudflareManager Faild to UploadImageToCDN of attachmentId:( {attachmentEto.Id} ) " +
                    $"with error: {(response.Data is null ? response.ErrorMessage : (response.Data.Errors?[0] ?? "").ToString())}");
            else
                throw new UserFriendlyException("CloudflareManager Faild to UploadImageToCDN", details: $"attachmentId: ( {attachmentEto.Id} ) " +
                    $"with error: {(response.Data is null ? response.ErrorMessage : (response.Data.Errors?[0] ?? "").ToString())}");
        }

        return response.Data;
    }

    public virtual async Task DeleteImageFromCDNAsync(AttachmentEto attachmentEto)
    {
        if (!await _settingProvider.IsTrueAsync(name: AttachmentSettings.Cloudflare.IsEnabled))
            return;

        if (attachmentEto.AttachmentType != AttachmentType.Photo)
            return;

        if (attachmentEto.CdnPath.IsNullOrWhiteSpace())
            return;

        var accountId = await _settingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.AccountId);
        var apiToken = await _settingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.ApiToken);

        var request = new RestRequest($"client/v4/accounts/{accountId}/images/v1/{attachmentEto.BlobId}", Method.Delete)
        {
            RequestFormat = DataFormat.Json,
        };

        request.AddHeader("Authorization", $"Bearer {apiToken}");

        var response = await GetClient().ExecuteAsync<CloudflareResponse>(request);

        if (!response.IsSuccessful || !response.Data.Success)
            throw new UserFriendlyException($"CloudflareManager Faild to DeleteImageFromCDN", details: $"attachmentId:( {attachmentEto.Id} ) " +
                $"with error: {(response.Data is null ? response.ErrorMessage : (response.Data.Errors?[0] ?? "").ToString())}");

        attachmentEto.CdnPath = null;
    }
}
