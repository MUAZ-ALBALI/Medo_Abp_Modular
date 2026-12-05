using Medo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Medo.Permissions;

public class MedoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MedoPermissions.GroupName);

        myGroup.AddPermission(MedoPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(MedoPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        var booksPermission = myGroup.AddPermission(MedoPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(MedoPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(MedoPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(MedoPermissions.Books.Delete, L("Permission:Books.Delete"));

        var authorsPermission = myGroup.AddPermission(MedoPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(MedoPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(MedoPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(MedoPermissions.Authors.Delete, L("Permission:Authors.Delete"));

        //Custom For Medo
        myGroup.AddPermission(MedoPermissions.HealthChecks, L("Permission:HealthChecks"), MultiTenancySides.Host);
        myGroup.AddPermission(MedoPermissions.Seq, L("Permission:Seq"), MultiTenancySides.Host);
        myGroup.AddPermission(MedoPermissions.MiniProfiler, L("Permission:MiniProfiler"), MultiTenancySides.Host);
        myGroup.AddPermission(MedoPermissions.Hangfire, L("Permission:Hangfire"), MultiTenancySides.Host);
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MedoResource>(name);
    }
}
