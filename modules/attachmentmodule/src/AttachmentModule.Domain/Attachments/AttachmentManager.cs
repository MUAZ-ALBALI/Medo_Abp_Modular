using BaseModule.Attachments;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.BlobStoring;
using Volo.Abp.Content;
using Volo.Abp.Domain.Services;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;
using Volo.Abp.Users;

namespace AttachmentModule.Attachments;

public class AttachmentManager : DomainService
{
    private readonly IAttachmentSettingsManager _attachmentSettingsManager;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IBlobContainerFactory _blobContainerFactory;
    private readonly IBackgroundJobManager _backgroundJobManager;
    private readonly ISettingManager _settingManager;
    private readonly ISettingProvider _settingProvider;
    private readonly IDistributedEventBus _distributedEventBus;
    private readonly ICurrentUser _currentUser;
    private readonly AttachmentOptions _options;

    public AttachmentManager(
        IAttachmentSettingsManager attachmentSettingsManager,
        IAttachmentRepository attachmentRepository,
        IBlobContainerFactory blobContainerFactory,
        IBackgroundJobManager backgroundJobManager,
        ISettingManager settingManager,
        ISettingProvider settingProvider,
        IDistributedEventBus distributedEventBus,
        ICurrentUser currentUser,
        IOptions<AttachmentOptions> options)
    {
        _attachmentSettingsManager = attachmentSettingsManager;
        _attachmentRepository = attachmentRepository;
        _blobContainerFactory = blobContainerFactory;
        _backgroundJobManager = backgroundJobManager;
        _settingManager = settingManager;
        _settingProvider = settingProvider;
        _distributedEventBus = distributedEventBus;
        _currentUser = currentUser;
        _options = options.Value;
    }

    public virtual async Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner, string param)
    {
        var definition = _options.GetDefinition(attachmentOwner);

        var settings = await _attachmentSettingsManager.GetSettingsAsync(attachmentOwner);

        //if param if null, then it still be called for Attachment Setting page
        if (definition.SettingProvider != null && !param.IsNullOrWhiteSpace())
        {
            //if (param.IsNullOrWhiteSpace())
            //throw new UserFriendlyException("Param is required, it must contains attrCode");

            var settingProvider = (IAttachmentSettingProvider)LazyServiceProvider.GetRequiredService(definition.SettingProvider);
            var configurations = await settingProvider.GetSettingsAsync(attachmentOwner, param);

            return new AttachmentsSettingsDto
            {
                AttachmentOwner = attachmentOwner,
                EntityLocalizationKey = definition.LocalizationKey,
                AcceptFiles = configurations.AcceptFiles,
                AllowedExtensions = configurations.AllowedExtensions,
                ItemLimit = configurations.ItemLimit,
                SizeLimit = configurations.SizeLimit,

                CompressImage = settings.CompressImage,
                AllowWatermark = settings.AllowWatermark,
                WatermarkPosition = settings.WatermarkPosition,
                Watermark_Persentage_Size = settings.Watermark_Persentage_Size,
                Watermark_Opacity = settings.Watermark_Opacity,
                Watermark_Margin_X = settings.Watermark_Margin_X,
                Watermark_Margin_Y = settings.Watermark_Margin_Y,

                LastStartProcess = settings.LastStartProcess
            };
        }

        return settings;
    }

    public virtual async Task<(string blobId, bool isCompressed)> ProcessFileAsync(
        string fileExtension,
        AttachmentType fileType,
        string attachmentOwner,
        AttachmentsSettingsDto settings,
        IRemoteStreamContent file,
        //if qqfile is null, it means the file is already uploaded and we need to process it from blob storage
        string blobId_if_file_null,
        bool isAlreadyCompressed)
    {
        if ((file == null && blobId_if_file_null.IsNullOrWhiteSpace()) ||
            file != null && !blobId_if_file_null.IsNullOrWhiteSpace())
            throw new UserFriendlyException("One of file or blobId is required");

        var blobContainer = _blobContainerFactory.Create(attachmentOwner);
        var blobId = blobId_if_file_null ?? (GuidGenerator.Create().ToString() + fileExtension);

        if (fileType == AttachmentType.Photo)
        {
            if (!isAlreadyCompressed)
                await blobContainer.SaveAsync(blobId, settings.CompressImage
                    ? await Imager.CompressAsync(file?.GetStream() ?? new MemoryStream(await blobContainer.GetAllBytesAsync(blobId_if_file_null)), fileExtension)
                    : file?.GetStream() ?? new MemoryStream(await blobContainer.GetAllBytesAsync(blobId_if_file_null)),
                //if blobId_if_file_null is not null, it means the file is already uploaded and we need to process it from blob storage,
                //so we override the existing file
                overrideExisting: !blobId_if_file_null.IsNullOrWhiteSpace());

            #region Watermark

            if (attachmentOwner != DefaultAttachmentOwner.Watermark)
            {
                var watermarks_DB = await _attachmentRepository.GetListAsync(x => x.AttachmentOwner == DefaultAttachmentOwner.Watermark &&
                    (x.OwnerId == DefaultAttachmentOwner.Watermark || x.OwnerId == attachmentOwner));

                if (settings.AllowWatermark && watermarks_DB.Count != 0)
                {
                    var watermarkBlopId = watermarks_DB.FirstOrDefault(x => x.OwnerId == attachmentOwner)?.BlobId
                        ?? watermarks_DB.FirstOrDefault(x => x.OwnerId == DefaultAttachmentOwner.Watermark)?.BlobId;

                    await blobContainer.SaveAsync($"{AttachmentExtensions.Watermark_folder_name}/{blobId}",
                        await Imager.ApplyWatermarkAsync(await blobContainer.GetAllBytesAsync(blobId), fileExtension,
                            await _blobContainerFactory.Create(DefaultAttachmentOwner.Watermark).GetAllBytesAsync(watermarkBlopId),
                            settings.WatermarkPosition, settings.Watermark_Margin_X, settings.Watermark_Margin_Y,
                            settings.Watermark_Persentage_Size, settings.Watermark_Opacity),
                        overrideExisting: true);
                }
                else
                {
                    await blobContainer.DeleteAsync($"{AttachmentExtensions.Watermark_folder_name}/{blobId}");
                }
            }

            #endregion

            return (blobId, settings.CompressImage);
        }
        else
        {
            //only save the file if it is not null, because if it is null, it means the file is already uploaded and we don't need to save it again
            if (file != null)
                await blobContainer.SaveAsync(blobId, file.GetStream());

            return (blobId, false);
        }
    }

    public virtual async Task ReProcessFilesAsync(AttachmentEto attachmentEto, AttachmentsSettingsDto settings, bool ignoreError = false)
    {
        try
        {
            await ProcessFileAsync(
                attachmentEto.Extension,
                attachmentEto.AttachmentType,
                attachmentEto.AttachmentOwner,
                settings,
                null,
                attachmentEto.BlobId,
                attachmentEto.Compressed);

            var attachmentDB = await _attachmentRepository.GetAsync(attachmentEto.Id);
            //keep the existing value of Compressed if it is already true, otherwise use the value from settings.CompressImage
            attachmentEto.Compressed = attachmentDB.Compressed || settings.CompressImage;
            attachmentEto.LastProcess = Clock.Now;

            attachmentDB.Compressed = attachmentEto.Compressed;
            attachmentDB.LastProcess = attachmentEto.LastProcess;
            await _attachmentRepository.UpdateAsync(attachmentDB, autoSave: true);

            await _distributedEventBus.PublishAsync(new AttachmentReProcessedEto(attachmentEto));
        }
        catch (Exception ex)
        {
            if (ignoreError)
                Logger.LogError(ex, $"AttachmentManager Faild to ReProcessFilesAsync of attachmentId:( {attachmentEto.Id} ) " +
                    $"with error: {ex.Message}");
            else
                throw new UserFriendlyException($"AttachmentManager Faild to ReProcessFilesAsync", details: $"attachmentId:( {attachmentEto.Id} ) " +
                    $"with error: {ex.Message}");
        }
    }

    public virtual async Task<string> ProcessFilesInBackgroundJobAsync(string attachmentOwner)
    {
        var definition = _options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        var lastStartProcess = await _settingProvider.GetAsync<DateTime>(name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, attachmentOwner), defaultValue: new DateTime(1970, 1, 1));
        if (lastStartProcess > new DateTime(1970, 1, 1))
            return $"Files already under processing for '{attachmentOwner}'";

        var count = await _attachmentRepository.CountAsync(x => x.AttachmentOwner == attachmentOwner);

        if (count > 0)
        {
            await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, attachmentOwner), value: Clock.Now.ToString(CultureInfo.InvariantCulture));

            // Reset LastProcess to null for all attachments of the given owner to ensure they are reprocessed
            await _attachmentRepository.UpdateLastProcessAsync(x => x.AttachmentOwner == attachmentOwner, lastProcess: null);

            await _backgroundJobManager.EnqueueAsync(new AttachmentBackgroundJobArgs
            {
                TenantId = CurrentTenant.Id,
                IdentityUserId = _currentUser.GetId(),
                AttachmentOwner = attachmentOwner,
                AttachmentsSettings = await GetSettingsAsync(attachmentOwner, null)
            });
        }

        return $"({count}) Total files to be processed for '{attachmentOwner}'";
    }
}
