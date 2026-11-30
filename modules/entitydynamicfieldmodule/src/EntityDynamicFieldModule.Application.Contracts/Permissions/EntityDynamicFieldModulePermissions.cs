using Volo.Abp.Reflection;

namespace EntityDynamicFieldModule.Permissions;

public class EntityDynamicFieldModulePermissions
{
    public const string GroupName = "EntityDynamicFieldModule";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(EntityDynamicFieldModulePermissions));
    }
}
