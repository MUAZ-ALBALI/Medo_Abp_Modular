using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;
using Volo.Abp.Application;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleApplicationModule),
    typeof(EntityDynamicFieldModuleDomainModule),
    typeof(EntityDynamicFieldModuleApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
    )]
public class EntityDynamicFieldModuleApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<EntityDynamicFieldModuleApplicationModule>();
    }
}
