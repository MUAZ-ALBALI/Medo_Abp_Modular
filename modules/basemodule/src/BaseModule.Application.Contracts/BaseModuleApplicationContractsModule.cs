using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class BaseModuleApplicationContractsModule : AbpModule
{

}
