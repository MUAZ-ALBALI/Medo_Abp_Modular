using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(NotificationModuleDomainModule),
    typeof(NotificationModuleTestBaseModule)
)]
public class NotificationModuleDomainTestModule : AbpModule
{

}
