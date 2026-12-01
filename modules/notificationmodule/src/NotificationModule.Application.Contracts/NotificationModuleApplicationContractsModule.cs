using BaseModule;
using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleApplicationContractsModule),
    typeof(NotificationModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class NotificationModuleApplicationContractsModule : AbpModule
{

}
