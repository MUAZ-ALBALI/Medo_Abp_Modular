using NotificationModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace NotificationModule.Permissions;

public class NotificationModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(NotificationModulePermissions.GroupName, L("Permission:NotificationModule"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<NotificationModuleResource>(name);
    }
}
