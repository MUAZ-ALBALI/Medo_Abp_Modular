using EntityDynamicFieldModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace EntityDynamicFieldModule.Permissions;

public class EntityDynamicFieldModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(EntityDynamicFieldModulePermissions.GroupName, L("Permission:EntityDynamicFieldModule"));

        myGroup.AddPermission(EntityDynamicFieldModulePermissions.Settings, L("Permission:EntityDynamicFields.Settings"), MultiTenancySides.Both);

        myGroup.AddPermission(EntityDynamicFieldModulePermissions.Default, L("Permission:EntityDynamicFieldModule"))
            .AddChild(EntityDynamicFieldModulePermissions.Update, L("Permission:EntityDynamicFieldModule.Edit"), MultiTenancySides.Both)
            .AddChild(EntityDynamicFieldModulePermissions.Delete, L("Permission:EntityDynamicFieldModule.Delete"), MultiTenancySides.Both);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EntityDynamicFieldModuleResource>(name);
    }
}
