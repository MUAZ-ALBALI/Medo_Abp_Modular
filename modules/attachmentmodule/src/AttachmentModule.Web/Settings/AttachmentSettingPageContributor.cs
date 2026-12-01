using AttachmentModule.Localization;
using AttachmentModule.Permissions;
using AttachmentModule.Web.Components.AttachmentsSettingsGroup;
using AttachmentModule.Web.Components.CloudflareSettingsGroup;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;

namespace AttachmentModule.Web.Settings;

public class AttachmentSettingPageContributor : ISettingPageContributor
{
    public async Task ConfigureAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();
        var l = context.ServiceProvider.GetService<IStringLocalizer<AttachmentModuleResource>>();


        if (await permissionChecker.IsGrantedAsync(AttachmentModulePermissions.Settings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "AttachmentModule.AttachmentsSettingsGroup",
                    l["AttachmentsSettingsGroup"].Value,
                    typeof(AttachmentsSettingsGroupViewComponent),
                    order: 5
                )
            );
        }

        if (await permissionChecker.IsGrantedAsync(AttachmentModulePermissions.CloudflareSettings))
        {
            context.Groups.Add(
                new SettingPageGroup(
                    "AttachmentModule.CloudflareSettingsGroup",
                    l["CloudflareSettingsGroup"].Value,
                    typeof(CloudflareSettingsGroupViewComponent),
                    order: 6
                )
            );
        }
    }

    public async Task<bool> CheckPermissionsAsync(SettingPageCreationContext context)
    {
        var permissionChecker = context.ServiceProvider.GetService<IPermissionChecker>();

        return
            await permissionChecker.IsGrantedAsync(AttachmentModulePermissions.Settings) ||
            await permissionChecker.IsGrantedAsync(AttachmentModulePermissions.CloudflareSettings);
    }
}
