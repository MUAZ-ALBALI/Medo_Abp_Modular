using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.Application;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleApplicationModule),
    typeof(NotificationModuleDomainModule),
    typeof(NotificationModuleApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
    )]
public class NotificationModuleApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<NotificationModuleApplicationModule>();
    }
}
