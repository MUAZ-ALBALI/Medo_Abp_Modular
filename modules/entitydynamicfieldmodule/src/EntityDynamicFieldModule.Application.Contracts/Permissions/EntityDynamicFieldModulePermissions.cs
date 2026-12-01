using Volo.Abp.Reflection;

namespace EntityDynamicFieldModule.Permissions;

public class EntityDynamicFieldModulePermissions
{
    public const string GroupName = "EntityDynamicFieldModule";
    public const string Settings = GroupName + ".Settings";
    public const string Default = GroupName + ".EntityDynamicFields";
    public const string Update = Default + ".Update";
    public const string Delete = Default + ".Delete";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(EntityDynamicFieldModulePermissions));
    }
}
