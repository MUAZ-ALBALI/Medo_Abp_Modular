using BaseModule.Web;
using EntityDynamicFieldModule.Localization;
using EntityDynamicFieldModule.Permissions;
using EntityDynamicFieldModule.Web.Menus;
using EntityDynamicFieldModule.Web.Settings;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement.Web;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;
using Volo.Abp.UI.Navigation;
using Volo.Abp.VirtualFileSystem;

namespace EntityDynamicFieldModule.Web;

[DependsOn(
    typeof(AbpSettingManagementWebModule),
    typeof(EntityDynamicFieldModuleHttpApiModule),
    typeof(BaseModuleWebModule),
    typeof(EntityDynamicFieldModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule),
    typeof(AbpMapperlyModule)
    )]
public class EntityDynamicFieldModuleWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(
                typeof(EntityDynamicFieldModuleResource),
                typeof(EntityDynamicFieldModuleDomainSharedModule).Assembly,
                typeof(EntityDynamicFieldModuleApplicationContractsModule).Assembly,
                typeof(EntityDynamicFieldModuleWebModule).Assembly
            );
        });

        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(EntityDynamicFieldModuleWebModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new EntityDynamicFieldModuleMenuContributor());
        });

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<EntityDynamicFieldModuleWebModule>();

            if (hostingEnvironment.IsDevelopment())
            {
                options.FileSets.ReplaceEmbeddedByPhysical<EntityDynamicFieldModuleWebModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}..{Path.DirectorySeparatorChar}modules/entitydynamicfieldmodule/src/EntityDynamicFieldModule.Web"));
            }
        });

        context.Services.AddMapperlyObjectMapper<EntityDynamicFieldModuleWebModule>();

        Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AuthorizePage("/EntityDynamicField/EntityDynamicFields/Index", EntityDynamicFieldModulePermissions.Default);
            options.Conventions.AddPageRoute("/EntityDynamicField/EntityDynamicFields/UpdateModal", "/EntityDynamicField/EntityDynamicFields/Create");
            options.Conventions.AddPageRoute("/EntityDynamicField/EntityDynamicFields/UpdateModal", "/EntityDynamicField/EntityDynamicFields/Update");
            options.Conventions.AddPageRoute("/EntityDynamicField/EntityDynamicFields/OptionModal", "/EntityDynamicField/EntityDynamicFields/CreateOption");
            options.Conventions.AddPageRoute("/EntityDynamicField/EntityDynamicFields/OptionModal", "/EntityDynamicField/EntityDynamicFields/UpdateOption");
        });

        if (hostingEnvironment.IsDevelopment())
        {
#pragma warning disable ASPDEPR003
            context.Services.AddRazorPages()
                .AddRazorRuntimeCompilation();
#pragma warning restore ASPDEPR003
        }

        Configure<SettingManagementPageOptions>(options =>
        {
            options.Contributors.Add(new EntityDynamicFieldSettingPageContributor());
        });
    }
}
