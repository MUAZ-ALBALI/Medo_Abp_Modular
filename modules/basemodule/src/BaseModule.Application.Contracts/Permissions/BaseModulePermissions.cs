using Volo.Abp.Reflection;

namespace BaseModule.Permissions;

public class BaseModulePermissions
{
    public const string GroupName = "BaseModule";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(BaseModulePermissions));
    }
}
