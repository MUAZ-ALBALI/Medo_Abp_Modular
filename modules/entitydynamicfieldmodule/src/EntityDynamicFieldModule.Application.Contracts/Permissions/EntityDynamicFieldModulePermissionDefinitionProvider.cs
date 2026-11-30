using EntityDynamicFieldModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace EntityDynamicFieldModule.Permissions;

public class EntityDynamicFieldModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(EntityDynamicFieldModulePermissions.GroupName, L("Permission:EntityDynamicFieldModule"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EntityDynamicFieldModuleResource>(name);
    }
}
