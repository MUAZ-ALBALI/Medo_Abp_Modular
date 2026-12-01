using BaseModule.Attachments;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace AttachmentModule.Attachments;

public class AttachmentSettingsManager : DomainService, IAttachmentSettingsManager
{
    private readonly ISettingProvider _settingProvider;
    private readonly ISettingManager _settingManager;
    private readonly AttachmentOptions _options;

    public AttachmentSettingsManager(
        ISettingProvider settingProvider,
        IOptions<AttachmentOptions> options,
        ISettingManager settingManager)
    {
        _settingProvider = settingProvider;
        _options = options.Value;
        _settingManager = settingManager;
    }

    public virtual async Task<AttachmentsSettingsDto> GetSettingsAsync(string attachmentOwner)
    {
        var definition = _options.GetDefinition(attachmentOwner);
        using var tenantDispose = definition.StoreOnHost ? CurrentTenant.Change(null) : default;

        var lastStartProcess = await _settingProvider.GetAsync<DateTime>(name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, attachmentOwner), defaultValue: new DateTime(1970, 1, 1));
        var result = new AttachmentsSettingsDto()
        {
            AttachmentOwner = attachmentOwner,
            EntityLocalizationKey = definition.LocalizationKey,
            AcceptFiles = await _settingProvider.GetOrNullAsync(string.Format(AttachmentSettings.AttachmentLimitation.AcceptFiles, attachmentOwner)),
            AllowedExtensions = await _settingProvider.GetOrNullAsync(string.Format(AttachmentSettings.AttachmentLimitation.AllowedExtensions, attachmentOwner)),
            ItemLimit = await _settingProvider.GetAsync<int>(string.Format(AttachmentSettings.AttachmentLimitation.ItemLimit, attachmentOwner)),
            SizeLimit = await _settingProvider.GetAsync<long>(string.Format(AttachmentSettings.AttachmentLimitation.SizeLimit, attachmentOwner)),

            CompressImage = await _settingProvider.IsTrueAsync(string.Format(AttachmentSettings.AttachmentLimitation.CompressImage, attachmentOwner)),
            AllowWatermark = await _settingProvider.IsTrueAsync(string.Format(AttachmentSettings.AttachmentLimitation.AllowWatermark, attachmentOwner)),
            WatermarkPosition = Enum.Parse<WatermarkPosition>(await _settingProvider.GetOrNullAsync(string.Format(AttachmentSettings.AttachmentLimitation.WatermarkPosition, attachmentOwner))),
            Watermark_Persentage_Size = await _settingProvider.GetAsync<int>(string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Persentage_Size, attachmentOwner)),
            Watermark_Opacity = await _settingProvider.GetAsync<double>(string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Opacity, attachmentOwner)),
            Watermark_Margin_X = await _settingProvider.GetAsync<int>(string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_X, attachmentOwner)),
            Watermark_Margin_Y = await _settingProvider.GetAsync<int>(string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_Y, attachmentOwner)),

            LastStartProcess = lastStartProcess == new DateTime(1970, 1, 1) ? null : lastStartProcess,
        };

        if (CurrentTenant.IsAvailable)
        {
            result.AllowWatermark = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(string.Format(AttachmentSettings.AttachmentLimitation.AllowWatermark, attachmentOwner), CurrentTenant.GetId(), false));

            lastStartProcess = Convert.ToDateTime(await _settingManager.GetOrNullForTenantAsync(name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, attachmentOwner), CurrentTenant.GetId(), false) ?? new DateTime(1970, 1, 1).ToString());
            result.LastStartProcess = lastStartProcess == new DateTime(1970, 1, 1) ? null : lastStartProcess;
        }

        return result;
    }
}