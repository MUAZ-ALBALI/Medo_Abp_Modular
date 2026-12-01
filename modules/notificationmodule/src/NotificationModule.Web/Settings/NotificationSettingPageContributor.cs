using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using NotificationModule.Localization;
using NotificationModule.Permissions;
using NotificationModule.Web.Components.FirebaseSettingsGroup;
using NotificationModule.Web.Components.NotificationSettingsGroup;
using NotificationModule.Web.Components.SmsSettingsGroup;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;

namespace NotificationModule.Web.Settings;

public class NotificationSettingPageContributor : ISettingPageContributor
{
    public async Task ConfigureAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();
        var l = context.ServiceProvider.GetService<IStringLocalizer<NotificationModuleResource>>();

        if (await permissionChecker.IsGrantedAsync(NotificationModulePermissions.Settings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "NotificationModule.NotificationSettingsGroup",
                    l["NotificationSettingsGroup"].Value,
                    typeof(NotificationSettingsGroupViewComponent),
                    order: 7
                )
            );
        }

        if (await permissionChecker.IsGrantedAsync(NotificationModulePermissions.FirebaseSettings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "NotificationModule.FirebaseSettingsGroup",
                    l["FirebaseSettingsGroup"].Value,
                    typeof(FirebaseSettingsGroupViewComponent),
                    order: 8
                )
            );
        }

        if (await permissionChecker.IsGrantedAsync(NotificationModulePermissions.SmsSettings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "NotificationModule.SmsSettingsGroup",
                    l["SmsSettingsGroup"].Value,
                    typeof(SmsSettingsGroupViewComponent),
                    order: 9
                )
            );
        }

    }

    public async Task<bool> CheckPermissionsAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();

        return
            await permissionChecker.IsGrantedAsync(NotificationModulePermissions.Settings) ||
            await permissionChecker.IsGrantedAsync(NotificationModulePermissions.FirebaseSettings) ||
            await permissionChecker.IsGrantedAsync(NotificationModulePermissions.SmsSettings);
    }
}
