using AttachmentModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace AttachmentModule.Permissions;

public class AttachmentModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AttachmentModulePermissions.GroupName, L("Permission:AttachmentModule"));

        myGroup.AddPermission(AttachmentModulePermissions.Settings, L("Permission:AttachmentModule.Settings"), MultiTenancySides.Both);
        myGroup.AddPermission(AttachmentModulePermissions.CloudflareSettings, L("Permission:AttachmentModule.CloudflareSettings"), MultiTenancySides.Both);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AttachmentModuleResource>(name);
    }
}
