using AttachmentModule.Localization;
using AttachmentModule.Web.Menus;
using AttachmentModule.Web.Settings;
using BaseModule.Web;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonX.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement.Web;
using Volo.Abp.SettingManagement.Web.Pages.SettingManagement;
using Volo.Abp.UI.Navigation;
using Volo.Abp.VirtualFileSystem;

namespace AttachmentModule.Web;

[DependsOn(
    typeof(AttachmentModuleHttpApiModule),
    typeof(BaseModuleWebModule),
    typeof(AbpSettingManagementWebModule),
    typeof(AttachmentModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcUiThemeSharedModule),
    typeof(AbpMapperlyModule)
    )]
public class AttachmentModuleWebModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(typeof(AttachmentModuleResource),
                typeof(AttachmentModuleDomainSharedModule).Assembly,
                typeof(AttachmentModuleApplicationContractsModule).Assembly,
                typeof(AttachmentModuleWebModule).Assembly);
        });

        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(AttachmentModuleWebModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        Configure<AbpNavigationOptions>(options =>
        {
            options.MenuContributors.Add(new AttachmentModuleMenuContributor());
        });

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<AttachmentModuleWebModule>();

            if (hostingEnvironment.IsDevelopment())
            {
                options.FileSets.ReplaceEmbeddedByPhysical<AttachmentModuleWebModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}..{Path.DirectorySeparatorChar}modules/attachmentmodule/src/AttachmentModule.Web"));
            }
        });

        context.Services.AddMapperlyObjectMapper<AttachmentModuleWebModule>();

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

        ConfigureBundles();

        Configure<SettingManagementPageOptions>(options =>
        {
            options.Contributors.Add(new AttachmentSettingPageContributor());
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
                    bundle.AddFiles(
                        "/magnific-popup/magnific-popup.css",
                        "/fine-uploader/fine-uploader-base.css",
                        "/fine-uploader/fine-uploader.css");

                    bundle.AddFiles("/attachment-global-styles.css");
                }
            );

            options.ScriptBundles.Configure(
                LeptonXThemeBundles.Scripts.Global,
                bundle =>
                {
                    bundle.AddFiles(
                        "/magnific-popup/jquery.magnific-popup.js",
                        "/fine-uploader/fine-uploader-base.js",
                        "/fine-uploader/fine-uploader.js");

                    bundle.AddFiles("/attachment-global-scripts.js");
                }
            );
        });
    }
}
