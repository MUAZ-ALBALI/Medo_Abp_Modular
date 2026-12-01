using FirebaseAdmin;
using Microsoft.AspNetCore.Authorization;
using NotificationModule.Permissions;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace NotificationModule.Firebase;

[Authorize]
public class FirebaseSettingsAppService : NotificationModuleAppService, IFirebaseSettingsAppService
{
    private readonly ISettingManager _settingManager;

    public FirebaseSettingsAppService(ISettingManager settingManager)
    {
        _settingManager = settingManager;
    }

    [Authorize(NotificationModulePermissions.FirebaseSettings)]
    public async Task<FirebaseSettingsDto> GetAsync()
    {
        var firebaseSettings = await GetConfigAsync();

        var result = new FirebaseSettingsDto
        {
            ApiKey = firebaseSettings.ApiKey,
            AuthDomain = firebaseSettings.AuthDomain,
            ProjectId = firebaseSettings.ProjectId,
            StorageBucket = firebaseSettings.StorageBucket,
            MessagingSenderId = firebaseSettings.MessagingSenderId,
            AppId = firebaseSettings.AppId,
            MeasurementId = firebaseSettings.MeasurementId,

            VapidKey = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.VapidKey),
            CredentialFileBlobId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.CredentialFileBlobId),

            IsEnabled = firebaseSettings.IsEnabled
        };

        if (CurrentTenant.IsAvailable)
        {
            result.VapidKey = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.VapidKey, CurrentTenant.GetId(), false);
            result.CredentialFileBlobId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.CredentialFileBlobId, CurrentTenant.GetId(), false);
        }

        return result;
    }

    [Authorize(NotificationModulePermissions.FirebaseSettings)]
    public async Task UpdateAsync(FirebaseSettingsDto input)
    {
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.ApiKey, value: input.ApiKey);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.AuthDomain, value: input.AuthDomain);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.ProjectId, value: input.ProjectId);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.StorageBucket, value: input.StorageBucket);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.MessagingSenderId, value: input.MessagingSenderId);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.AppId, value: input.AppId);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.MeasurementId, value: input.MeasurementId);
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.VapidKey, value: input.VapidKey);

        if (input.CredentialFileBlobId.IsNullOrWhiteSpace() && input.IsEnabled)
            throw new UserFriendlyException("Firebase credential file not uploaded yet");
        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.CredentialFileBlobId, value: input.CredentialFileBlobId);

        //we are deleting the existing app instance when the file is updated, so the FirebaseManager can Create the new instance with the new file
        var appName = CurrentTenant.Id?.ToString() ?? "Host";
        var existingApp = FirebaseApp.GetInstance(appName);
        if (existingApp != null)
            FirebaseApp.GetInstance(appName).Delete();

        await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: FirebaseSettings.Setting.IsEnabled, value: input.IsEnabled.ToString());
    }

    [DisableAuditing]
    public async Task<FirebaseScriptSettingDto> GetConfigAsync()
    {
        var result = new FirebaseScriptSettingDto
        {
            ApiKey = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.ApiKey),
            AuthDomain = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.AuthDomain),
            ProjectId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.ProjectId),
            StorageBucket = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.StorageBucket),
            MessagingSenderId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.MessagingSenderId),
            AppId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.AppId),
            MeasurementId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.MeasurementId),

            //hide folloeing due to not be send to js 
            //VapidKey = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.VapidKey),
            //CredentialFileBlobId = await SettingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.CredentialFileBlobId),

            IsEnabled = await SettingProvider.IsTrueAsync(name: FirebaseSettings.Setting.IsEnabled),
        };

        if (CurrentTenant.IsAvailable)
        {
            result.ApiKey = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.ApiKey, CurrentTenant.GetId(), false);
            result.AuthDomain = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.AuthDomain, CurrentTenant.GetId(), false);
            result.ProjectId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.ProjectId, CurrentTenant.GetId(), false);
            result.StorageBucket = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.StorageBucket, CurrentTenant.GetId(), false);
            result.MessagingSenderId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.MessagingSenderId, CurrentTenant.GetId(), false);
            result.AppId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.AppId, CurrentTenant.GetId(), false);
            result.MeasurementId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.MeasurementId, CurrentTenant.GetId(), false);

            //hide folloeing due to not be send to js 
            //result.VapidKey = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.VapidKey, CurrentTenant.GetId(), false);
            //result.CredentialFileBlobId = await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.CredentialFileBlobId, CurrentTenant.GetId(), false);

            result.IsEnabled = Convert.ToBoolean(await _settingManager.GetOrNullForTenantAsync(FirebaseSettings.Setting.IsEnabled, CurrentTenant.GetId(), false));
        }

        return result;
    }
}
