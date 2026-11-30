using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(EntityDynamicFieldModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class EntityDynamicFieldModuleApplicationContractsModule : AbpModule
{

}
