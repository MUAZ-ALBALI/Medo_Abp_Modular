using BaseModule.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace BaseModule.Permissions;

public class BaseModulePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        //var myGroup = context.AddGroup(BaseModulePermissions.GroupName, L("Permission:BaseModule"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BaseModuleResource>(name);
    }
}
