using BaseModule.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using NotificationModule.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace NotificationModule.Notifications;

[Authorize]
public class NotificationSettingsAppService : NotificationModuleAppService, INotificationSettingsAppService
{
    private readonly ISettingManager _settingManager;
    private readonly NotificationTypeOptions _options;

    public NotificationSettingsAppService(
        ISettingManager settingManager,
        IOptions<NotificationTypeOptions> options)
    {
        _settingManager = settingManager;
        _options = options.Value;
    }

    [Authorize(NotificationModulePermissions.Settings)]
    public async Task<NotificationSettingsDto> GetAsync()
    {
        var result = new NotificationSettingsDto
        {
            NotificationSettings = [],
        };

        var notificationTypeDefinitions = _options.GetDefinitions()
            .WhereIf(CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Host)
            .WhereIf(!CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Tenant)
            .ToList();

        foreach (var notificationTypeDefinition in notificationTypeDefinitions)
        {
            result.NotificationSettings.Add(new NotificationSettingDto
            {
                NotificationType = notificationTypeDefinition.Name,
                EntityLocalizationKey = notificationTypeDefinition.LocalizationKey,
                NotificationSettingChannels = []
            });

            foreach (var channel in Enum.GetValues<NotificationChannel>())
                result.NotificationSettings.FirstOrDefault(x => x.NotificationType == notificationTypeDefinition.Name).NotificationSettingChannels
                    .Add(new NotificationSettingDto.NotificationSettingChannelDto
                    {
                        NotificationChannel = channel,
                        IsEnabled = await SettingProvider.IsTrueAsync(name: string.Format(NotificationSettings.Provider.IsEnabled, notificationTypeDefinition.Name, channel))
                    });
        }

        return result;
    }

    [Authorize(NotificationModulePermissions.Settings)]
    public async Task UpdateAsync(NotificationSettingsDto input)
    {
        var notificationTypes = _options.GetDefinitions()
            .WhereIf(CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Host)
            .WhereIf(!CurrentTenant.IsAvailable, x => x.MultiTenancySides != MultiTenancySides.Tenant)
            .Select(x => x.Name).ToList();

        foreach (var notificationTypeSettings in input.NotificationSettings.Where(x => notificationTypes.Contains(x.NotificationType)))
            foreach (var channel in Enum.GetValues<NotificationChannel>())
                await _settingManager.SetForTenantOrGlobalAsync(tenantId: CurrentTenant.Id, name: string.Format(NotificationSettings.Provider.IsEnabled, notificationTypeSettings.NotificationType, channel),
                    value: notificationTypeSettings.NotificationSettingChannels.FirstOrDefault(c => c.NotificationChannel == channel).IsEnabled.ToString());
    }
}
