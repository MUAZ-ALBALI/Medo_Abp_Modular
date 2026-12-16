using EntityDynamicFieldModule.Permissions;
using EntityDynamicFieldModule.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace EntityDynamicFieldModule.EntityDynamicFields;

[Authorize(EntityDynamicFieldModulePermissions.Settings)]
public class EntityDynamicFieldsSettingsAppService : EntityDynamicFieldModuleAppService, IEntityDynamicFieldsSettingsAppService
{
    private readonly ISettingManager _settingManager;
    private readonly EntityDynamicFieldOptions _options;

    public EntityDynamicFieldsSettingsAppService(
        ISettingManager settingManager,
        IOptions<EntityDynamicFieldOptions> options)
    {
        _settingManager = settingManager;
        _options = options.Value;
    }

    [AllowAnonymous]
    public async Task<List<EntityDynamicFieldSettingsDto>> GetAsync()
    {
        var result = new List<EntityDynamicFieldSettingsDto>();

        foreach (var definition in _options.GetDefinitions()
            .WhereIf(CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Host)
            .WhereIf(!CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Tenant))
        {
            var isEnabled = await SettingProvider.IsTrueAsync(name: string.Format(EntityDynamicFieldModuleSettings.Setting.IsEnabled, definition.Name));
            var allowedFieldsCount = await SettingProvider.GetAsync<int>(name: string.Format(EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount, definition.Name));

            if (CurrentTenant.IsAvailable)
            {
                isEnabled = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(string.Format(EntityDynamicFieldModuleSettings.Setting.IsEnabled, definition.Name), CurrentTenant.GetId(), false));
                allowedFieldsCount = Convert.ToInt32(await _settingManager.GetOrNullForTenantAsync(string.Format(EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount, definition.Name), CurrentTenant.GetId(), false));
            }

            result.Add(new EntityDynamicFieldSettingsDto
            {
                EntityName = definition.Name,
                EntityLocalizationKey = definition.LocalizationKey,
                IsEnabled = isEnabled,
                AllowedFieldsCount = allowedFieldsCount
            });
        }

        return result;
    }

    public async Task UpdateAsync(List<EntityDynamicFieldSettingsDto> input)
    {
        foreach (var definition in _options.GetDefinitions()
            .WhereIf(CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Host)
            .WhereIf(!CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Tenant))
        {
            var item = input.FirstOrDefault(x => x.EntityName == definition.Name);
            if (item is null)
                continue;

            await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(EntityDynamicFieldModuleSettings.Setting.IsEnabled, item.EntityName), value: item.IsEnabled.ToString());
            await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount, item.EntityName), value: item.AllowedFieldsCount.ToString());
        }
    }


    [AllowAnonymous]
    [DisableAuditing]
    [RemoteService(false)]
    public async Task<List<EntityDynamicFieldSettingsDto>> GetEnabledsAsync()
    {
        var result = new List<EntityDynamicFieldSettingsDto>();

        foreach (var definition in _options.GetDefinitions()
            .WhereIf(CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Host)
            .WhereIf(!CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Tenant))
        {
            var isEnabled = await SettingProvider.IsTrueAsync(name: string.Format(EntityDynamicFieldModuleSettings.Setting.IsEnabled, definition.Name));
            var allowedFieldsCount = await SettingProvider.GetAsync<int>(name: string.Format(EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount, definition.Name));

            if (CurrentTenant.IsAvailable)
            {
                isEnabled = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(string.Format(EntityDynamicFieldModuleSettings.Setting.IsEnabled, definition.Name), CurrentTenant.GetId(), false));
                allowedFieldsCount = Convert.ToInt32(await _settingManager.GetOrNullForTenantAsync(string.Format(EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount, definition.Name), CurrentTenant.GetId(), false));
            }

            result.Add(new EntityDynamicFieldSettingsDto
            {
                EntityName = definition.Name,
                EntityLocalizationKey = definition.LocalizationKey,
                IsEnabled = isEnabled,
                AllowedFieldsCount = allowedFieldsCount
            });
        }

        return [.. result.Where(x => x.IsEnabled)];
    }
}
