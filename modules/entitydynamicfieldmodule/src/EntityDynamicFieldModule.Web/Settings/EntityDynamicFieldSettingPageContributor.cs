using EntityDynamicFieldModule.Localization;
using EntityDynamicFieldModule.Permissions;
using EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsSettingsGroup;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;

namespace EntityDynamicFieldModule.Web.Settings;

public class EntityDynamicFieldSettingPageContributor : ISettingPageContributor
{
    public async Task ConfigureAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();
        var l = context.ServiceProvider.GetService<IStringLocalizer<EntityDynamicFieldModuleResource>>();

        if (await permissionChecker.IsGrantedAsync(EntityDynamicFieldModulePermissions.Settings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "EntityDynamicFieldModule.EntityDynamicFieldsSettingsGroup",
                    l["EntityDynamicFieldsSettingsGroup"].Value,
                    typeof(EntityDynamicFieldsSettingsGroupViewComponent),
                    order: 10
                )
            );
        }

    }

    public async Task<bool> CheckPermissionsAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();

        return
            await permissionChecker.IsGrantedAsync(EntityDynamicFieldModulePermissions.Settings);
    }
}
