using AttachmentModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace AttachmentModule.Permissions;

public class AttachmentModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AttachmentModulePermissions.GroupName, L("Permission:AttachmentModule"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AttachmentModuleResource>(name);
    }
}
