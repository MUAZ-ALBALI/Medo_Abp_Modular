using BaseModule.DataAnnotations;
using BaseModule.Localization;
using Localization.Resources.AbpUi;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.DataAnnotations;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class BaseModuleHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(BaseModuleHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<BaseModuleResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });

        context.Services.Replace(ServiceDescriptor.Singleton<IValidationAttributeAdapterProvider, CustomAbpValidationAttributeAdapterProvider>());
        context.Services.AddSingleton<AbpValidationAttributeAdapterProvider>();
    }
}
