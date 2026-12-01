using BaseModule;
using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleDomainTestModule),
    typeof(NotificationModuleDomainModule),
    typeof(NotificationModuleTestBaseModule)
)]
public class NotificationModuleDomainTestModule : AbpModule
{

}
