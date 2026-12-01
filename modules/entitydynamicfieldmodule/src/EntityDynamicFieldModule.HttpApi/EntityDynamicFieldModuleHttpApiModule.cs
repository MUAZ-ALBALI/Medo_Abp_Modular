using BaseModule;
using Localization.Resources.AbpUi;
using EntityDynamicFieldModule.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleHttpApiModule),
    typeof(EntityDynamicFieldModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class EntityDynamicFieldModuleHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(EntityDynamicFieldModuleHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<EntityDynamicFieldModuleResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
