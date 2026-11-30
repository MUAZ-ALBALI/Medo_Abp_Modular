using Localization.Resources.AbpUi;
using AttachmentModule.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace AttachmentModule;

[DependsOn(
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
    }
}
