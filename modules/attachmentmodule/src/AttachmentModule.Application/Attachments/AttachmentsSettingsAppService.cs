using AttachmentModule.Permissions;
using BaseModule.Attachments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.SettingManagement;

namespace AttachmentModule.Attachments;

[Authorize(AttachmentModulePermissions.Settings)]
public class AttachmentsSettingsAppService : AttachmentModuleAppService, IAttachmentsSettingsAppService
{
    private readonly ISettingManager _settingManager;
    private readonly AttachmentManager _attachmentManager;
    private readonly AttachmentOptions _options;

    public AttachmentsSettingsAppService(
        ISettingManager settingManager,
        AttachmentManager attachmentManager,
        IOptions<AttachmentOptions> options)
    {
        _settingManager = settingManager;
        _attachmentManager = attachmentManager;
        _options = options.Value;
    }

    public virtual async Task<List<AttachmentsSettingsDto>> GetAsync()
    {
        var result = new List<AttachmentsSettingsDto>();

        var attachmentOwners = _options.GetDefinitions().WhereIf(CurrentTenant.IsAvailable, x => !x.StoreOnHost).Select(x => x.Name);
        foreach (var attachmentOwner in attachmentOwners)
            result.Add(await _attachmentManager.GetSettingsAsync(attachmentOwner, null));

        return result;
    }

    public virtual async Task UpdateAsync(List<AttachmentsSettingsDto> input)
    {
        var attachmentOwners = _options.GetDefinitions().WhereIf(CurrentTenant.IsAvailable, x => !x.StoreOnHost).Select(x => x.Name);
        foreach (var attachmentOwner in input.Where(x => attachmentOwners.Contains(x.AttachmentOwner)))
        {
            await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.CompressImage, attachmentOwner.AttachmentOwner), value: attachmentOwner.CompressImage.ToString());

            if (attachmentOwner.AttachmentOwner != DefaultAttachmentOwner.Watermark)
            {
                if (attachmentOwner.AllowedExtensions.Split(",", StringSplitOptions.RemoveEmptyEntries).Any(x => !x.StartsWith('.')))
                    throw new BusinessException($"AllowedExtensions of '{attachmentOwner.AttachmentOwner}', must be comma separated and start with '.'");

                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.AcceptFiles, attachmentOwner.AttachmentOwner), value: attachmentOwner.AcceptFiles);
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.AllowedExtensions, attachmentOwner.AttachmentOwner), value: attachmentOwner.AllowedExtensions);
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.ItemLimit, attachmentOwner.AttachmentOwner), value: attachmentOwner.ItemLimit.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.SizeLimit, attachmentOwner.AttachmentOwner), value: attachmentOwner.SizeLimit.ToString());

                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.AllowWatermark, attachmentOwner.AttachmentOwner), value: attachmentOwner.AllowWatermark.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.WatermarkPosition, attachmentOwner.AttachmentOwner), value: attachmentOwner.WatermarkPosition.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Persentage_Size, attachmentOwner.AttachmentOwner), value: attachmentOwner.Watermark_Persentage_Size.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Opacity, attachmentOwner.AttachmentOwner), value: attachmentOwner.Watermark_Opacity.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_X, attachmentOwner.AttachmentOwner), value: attachmentOwner.Watermark_Margin_X.ToString());
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_Y, attachmentOwner.AttachmentOwner), value: attachmentOwner.Watermark_Margin_Y.ToString());
            }
        }
    }

    public virtual async Task<string> ProcessFilesAsync(string attachmentOwner)
    {
        return await _attachmentManager.ProcessFilesInBackgroundJobAsync(attachmentOwner);
    }
}