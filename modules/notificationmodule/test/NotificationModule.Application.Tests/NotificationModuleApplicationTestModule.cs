using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(NotificationModuleApplicationModule),
    typeof(NotificationModuleDomainTestModule)
    )]
public class NotificationModuleApplicationTestModule : AbpModule
{

}
