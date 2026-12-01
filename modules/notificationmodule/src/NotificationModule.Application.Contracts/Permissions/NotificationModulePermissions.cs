using Volo.Abp.Reflection;

namespace NotificationModule.Permissions;

public class NotificationModulePermissions
{
    public const string GroupName = "NotificationModule";
    public const string Settings = GroupName + ".Settings";
    public const string FirebaseSettings = GroupName + ".FirebaseSettings";
    public const string SmsSettings = GroupName + ".SmsSettings";
    public const string Sms = GroupName + ".Sms";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(NotificationModulePermissions));
    }
}
