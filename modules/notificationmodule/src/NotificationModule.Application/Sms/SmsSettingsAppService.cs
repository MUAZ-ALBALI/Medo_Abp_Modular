using Microsoft.AspNetCore.Authorization;
using NotificationModule.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace NotificationModule.Sms;

[Authorize(NotificationModulePermissions.SmsSettings)]
public class SmsSettingsAppService : NotificationModuleAppService, ISmsSettingsAppService
{
    private readonly ISettingManager _settingManager;
    private readonly IEnumerable<ISmsProvider> _smsProviders;
    public SmsSettingsAppService(ISettingManager settingManager,
        IEnumerable<ISmsProvider> smsProviders)
    {
        _settingManager = settingManager;
        _smsProviders = smsProviders;
    }

    public async Task<SmsSettingsDto> GetAsync()
    {
        var result = new SmsSettingsDto
        {
            IsEnabled = await SettingProvider.IsTrueAsync(name: SmsSettings.Setting.IsEnabled),

            MaxAttempts = await SettingProvider.GetAsync<int>(name: SmsSettings.Setting.MaxAttempts),

            ApiKey = await SettingProvider.GetOrNullAsync(name: SmsSettings.Setting.ApiKey),
            ApiSecret = await SettingProvider.GetOrNullAsync(name: SmsSettings.Setting.ApiSecret),

            ActiveProvider = await SettingProvider.GetOrNullAsync(name: SmsSettings.Setting.ActiveProvider),
            SmsProvider = [.. _smsProviders.Select(p => p.Name)]
        };

        if (CurrentTenant.IsAvailable)
        {
            result.IsEnabled = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(SmsSettings.Setting.IsEnabled, CurrentTenant.GetId(), false));

            result.ApiKey = await _settingManager.GetOrNullForTenantAsync(SmsSettings.Setting.ApiKey, CurrentTenant.GetId(), false);
            result.ApiSecret = await _settingManager.GetOrNullForTenantAsync(SmsSettings.Setting.ApiSecret, CurrentTenant.GetId(), false);

            result.ActiveProvider = await _settingManager.GetOrNullForTenantAsync(SmsSettings.Setting.ActiveProvider, CurrentTenant.GetId(), false);
        }

        return result;
    }

    public async Task UpdateAsync(SmsSettingsDto input)
    {
        if (input.ActiveProvider.IsNullOrWhiteSpace() || !_smsProviders.Select(p => p.Name).Contains(input.ActiveProvider))
            input.IsEnabled = false;

        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: SmsSettings.Setting.IsEnabled, value: input.IsEnabled.ToString());
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: SmsSettings.Setting.MaxAttempts, value: input.MaxAttempts.ToString());
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: SmsSettings.Setting.ApiKey, value: input.ApiKey);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: SmsSettings.Setting.ApiSecret, value: input.ApiSecret);

        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: SmsSettings.Setting.ActiveProvider, value: input.ActiveProvider);
    }
}
