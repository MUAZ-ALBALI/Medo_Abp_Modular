using BaseModule.Localization;
using BaseModule.Web.Components.HeadScript;
using BaseModule.Web.Menus;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonX.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.AspNetCore.Mvc.UI.Theming;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement.Web;
using Volo.Abp.Ui.LayoutHooks;
using Volo.Abp.UI.Navigation;
using Volo.Abp.VirtualFileSystem;

namespace BaseModule.Web;

[DependsOn(
    typeof(AbpSettingManagementWebModule),
    typeof(BaseModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule),
    typeof(AbpMapperlyModule)
    )]
public class BaseModuleWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(typeof(BaseModuleResource),
                typeof(BaseModuleDomainSharedModule).Assembly,
                typeof(BaseModuleApplicationContractsModule).Assembly,
                typeof(BaseModuleWebModule).Assembly);
        });

        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(BaseModuleWebModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new BaseModuleMenuContributor());
        });

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BaseModuleWebModule>();

            if (hostingEnvironment.IsDevelopment())
            {
                options.FileSets.ReplaceEmbeddedByPhysical<BaseModuleWebModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}..{Path.DirectorySeparatorChar}modules/BaseModule/src/BaseModule.Web"));
            }
        });

        context.Services.AddMapperlyObjectMapper<BaseModuleWebModule>();

        Configure<RazorPagesOptions>(options =>
        {
            //Configure authorization.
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
                LayoutHooks.Head.Last,
                typeof(HeadScriptViewComponent),
                layout: StandardLayouts.Application
            );
            options.Add(
                LayoutHooks.Head.Last,
                typeof(HeadScriptViewComponent),
                layout: StandardLayouts.Account
            );
            options.Add(
                LayoutHooks.Head.Last,
                typeof(HeadScriptViewComponent),
                layout: StandardLayouts.Empty
            );
            options.Add(
                LayoutHooks.Head.Last,
                typeof(HeadScriptViewComponent),
                layout: StandardLayouts.Public
            );
        });

        ConfigureBundles();
    }

    private void ConfigureBundles()
    {
        Configure<AbpBundlingOptions>(options =>
        {
            options.StyleBundles.Configure(
                LeptonXThemeBundles.Styles.Global,
                bundle =>
                {
                    bundle.AddFiles("https://cdn.jsdelivr.net/npm/intl-tel-input@25.15.0/build/css/intlTelInput.min.css");
                    bundle.AddFiles("/base-global-styles.css");
                }
            );

            options.ScriptBundles.Configure(
                LeptonXThemeBundles.Scripts.Global,
                bundle =>
                {
                    bundle.AddFiles(
                        "/base-global-scripts.js",
                        "/base-datatables_renderers.js",
                        "https://cdn.jsdelivr.net/npm/intl-tel-input@25.15.0/build/js/intlTelInput.js",
                        "/intlTelInput.js");
                }
            );
        });
    }
}
