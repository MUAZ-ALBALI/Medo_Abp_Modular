using NotificationModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace NotificationModule.Permissions;

public class NotificationModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(NotificationModulePermissions.GroupName, L("Permission:NotificationModule"));

        myGroup.AddPermission(NotificationModulePermissions.Settings, L("Permission:NotificationModule.Settings"), MultiTenancySides.Both);
        myGroup.AddPermission(NotificationModulePermissions.FirebaseSettings, L("Permission:NotificationModule.FirebaseSettings"), MultiTenancySides.Both);
        myGroup.AddPermission(NotificationModulePermissions.SmsSettings, L("Permission:NotificationModule.SmsSettings"), MultiTenancySides.Both);

        myGroup.AddPermission(NotificationModulePermissions.Sms, L("Permission:NotificationModule.Sms"), MultiTenancySides.Both);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<NotificationModuleResource>(name);
    }
}
