using AttachmentModule.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace AttachmentModule.Attachments;

[Authorize(AttachmentModulePermissions.CloudflareSettings)]
public class CloudflareSettingsAppService : AttachmentModuleAppService, ICloudflareSettingsAppService
{
    private readonly ISettingManager _settingManager;

    public CloudflareSettingsAppService(ISettingManager settingManager)
    {
        _settingManager = settingManager;
    }

    public virtual async Task<CloudflareSettingsDto> GetAsync()
    {
        var result = new CloudflareSettingsDto
        {
            IsEnabled = await SettingProvider.IsTrueAsync(name: AttachmentSettings.Cloudflare.IsEnabled),
            AccountId = await SettingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.AccountId),
            AccountHash = await SettingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.AccountHash),
            ApiToken = await SettingProvider.GetOrNullAsync(name: AttachmentSettings.Cloudflare.ApiToken)
        };

        if (CurrentTenant.IsAvailable)
        {
            result.IsEnabled = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(AttachmentSettings.Cloudflare.IsEnabled, CurrentTenant.GetId(), false));
            result.AccountId = await _settingManager.GetOrNullForTenantAsync(AttachmentSettings.Cloudflare.AccountId, CurrentTenant.GetId(), false);
            result.AccountHash = await _settingManager.GetOrNullForTenantAsync(AttachmentSettings.Cloudflare.AccountHash, CurrentTenant.GetId(), false);
            result.ApiToken = await _settingManager.GetOrNullForTenantAsync(AttachmentSettings.Cloudflare.ApiToken, CurrentTenant.GetId(), false);
        }

        return result;
    }

    public virtual async Task UpdateAsync(CloudflareSettingsDto input)
    {
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: AttachmentSettings.Cloudflare.IsEnabled, value: input.IsEnabled.ToString());
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: AttachmentSettings.Cloudflare.AccountId, value: input.AccountId);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: AttachmentSettings.Cloudflare.AccountHash, value: input.AccountHash);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: AttachmentSettings.Cloudflare.ApiToken, value: input.ApiToken);
    }
}
