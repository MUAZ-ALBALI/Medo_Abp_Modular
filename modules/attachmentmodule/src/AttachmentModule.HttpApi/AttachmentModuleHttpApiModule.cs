using AttachmentModule.Attachments;
using AttachmentModule.Localization;
using BaseModule;
using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleHttpApiModule),
    typeof(AttachmentModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class AttachmentModuleHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(AttachmentModuleHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<AttachmentModuleResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });

        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.FormBodyBindingIgnoredTypes.Add(typeof(UploadFile));
            options.ConventionalControllers.FormBodyBindingIgnoredTypes.Add(typeof(FineUploadFile));
        });
    }
}
