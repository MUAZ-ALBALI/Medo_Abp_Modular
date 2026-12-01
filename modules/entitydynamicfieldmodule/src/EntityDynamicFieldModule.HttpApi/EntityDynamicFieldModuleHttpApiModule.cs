using BaseModule;
using EntityDynamicFieldModule.DataAnnotations;
using EntityDynamicFieldModule.Localization;
using Localization.Resources.AbpUi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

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

        Configure<MvcOptions>(options =>
        {
            options.ModelBinderProviders.Insert(3, new AbpDynamicFieldValueDictionaryModelBinderProvider());
        });
    }
}
