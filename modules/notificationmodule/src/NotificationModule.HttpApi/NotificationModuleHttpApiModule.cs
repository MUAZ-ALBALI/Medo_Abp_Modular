using BaseModule;
using Localization.Resources.AbpUi;
using NotificationModule.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleHttpApiModule),
    typeof(NotificationModuleApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class NotificationModuleHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(NotificationModuleHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<NotificationModuleResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
