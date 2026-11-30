using Volo.Abp.Reflection;

namespace AttachmentModule.Permissions;

public class AttachmentModulePermissions
{
    public const string GroupName = "AttachmentModule";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(AttachmentModulePermissions));
    }
}
