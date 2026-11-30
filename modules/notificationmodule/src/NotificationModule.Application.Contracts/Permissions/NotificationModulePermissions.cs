using Volo.Abp.Reflection;

namespace NotificationModule.Permissions;

public class NotificationModulePermissions
{
    public const string GroupName = "NotificationModule";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(NotificationModulePermissions));
    }
}
