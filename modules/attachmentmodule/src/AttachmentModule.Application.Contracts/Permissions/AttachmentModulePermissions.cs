using Volo.Abp.Reflection;

namespace AttachmentModule.Permissions;

public class AttachmentModulePermissions
{
    public const string GroupName = "AttachmentModule";
    public const string Settings = GroupName + ".Settings";
    public const string CloudflareSettings = GroupName + ".CloudflareSettings";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(AttachmentModulePermissions));
    }
}
