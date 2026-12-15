using BaseModule.Web;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NotificationModule.Localization;
using NotificationModule.Permissions;
using NotificationModule.Web.Components.FirebaseScript;
using NotificationModule.Web.Menus;
using NotificationModule.Web.Settings;
using System.IO;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonX.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared.Toolbars;
using Volo.Abp.AspNetCore.Mvc.UI.Theming;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement.Web;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;
using Volo.Abp.Ui.LayoutHooks;
using Volo.Abp.UI.Navigation;
using Volo.Abp.VirtualFileSystem;

namespace NotificationModule.Web;

[DependsOn(
    typeof(AbpSettingManagementWebModule),
    typeof(NotificationModuleHttpApiModule),
    typeof(BaseModuleWebModule),
    typeof(NotificationModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule),
    typeof(AbpMapperlyModule)
    )]
public class NotificationModuleWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(typeof(NotificationModuleResource),
                typeof(NotificationModuleDomainSharedModule).Assembly,
                typeof(NotificationModuleApplicationContractsModule).Assembly,
                typeof(NotificationModuleWebModule).Assembly);
        });

        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(NotificationModuleWebModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new NotificationModuleMenuContributor());
        });
        Configure<AbpToolbarOptions>(options =>
        {
            options.Contributors.Add(new NotificationModuleToolbarContributor());
        });

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<NotificationModuleWebModule>();

            if (hostingEnvironment.IsDevelopment())
            {
                options.FileSets.ReplaceEmbeddedByPhysical<NotificationModuleWebModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}..{Path.DirectorySeparatorChar}modules/NotificationModule/src/NotificationModule.Web"));
            }
        });

        context.Services.AddMapperlyObjectMapper<NotificationModuleWebModule>();

        Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AuthorizePage("/Notification/Sms/Index", NotificationModulePermissions.Sms);
        });

        if (hostingEnvironment.IsDevelopment())
        {
#pragma warning disable ASPDEPR003
            context.Services.AddRazorPages()
                .AddRazorRuntimeCompilation();
#pragma warning restore ASPDEPR003
        }

        Configure<AbpLayoutHookOptions>(options =>
        {
            options.Add(
                LayoutHooks.Body.Last,
                typeof(FirebaseScriptViewComponent),
                layout: StandardLayouts.Application
            );
        });

        ConfigureBundles();

        Configure<SettingManagementPageOptions>(options =>
        {
            options.Contributors.Add(new NotificationSettingPageContributor());
        });
    }

    private void ConfigureBundles()
    {
        Configure<AbpBundlingOptions>(options =>
        {
            options.StyleBundles.Configure(
                LeptonXThemeBundles.Styles.Global,
                bundle =>
                {
                    bundle.AddFiles("/notification-global-styles.css");
                }
            );

            options.ScriptBundles.Configure(
                LeptonXThemeBundles.Scripts.Global,
                bundle =>
                {
                    bundle.AddFiles("/notification-global-scripts.js");
                }
            );
        });
    }
}
