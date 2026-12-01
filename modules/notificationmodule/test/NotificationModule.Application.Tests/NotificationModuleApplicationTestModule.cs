using BaseModule;
using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleApplicationTestModule),
    typeof(NotificationModuleApplicationModule),
    typeof(NotificationModuleDomainTestModule)
    )]
public class NotificationModuleApplicationTestModule : AbpModule
{

}
