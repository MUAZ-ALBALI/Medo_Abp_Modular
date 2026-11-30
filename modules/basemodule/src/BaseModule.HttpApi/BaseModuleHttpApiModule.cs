using Localization.Resources.AbpUi;
using BaseModule.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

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
    }
}
