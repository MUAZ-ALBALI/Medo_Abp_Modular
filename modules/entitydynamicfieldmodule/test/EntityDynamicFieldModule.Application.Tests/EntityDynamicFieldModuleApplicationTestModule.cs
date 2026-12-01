using BaseModule;
using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleApplicationTestModule),
    typeof(EntityDynamicFieldModuleApplicationModule),
    typeof(EntityDynamicFieldModuleDomainTestModule)
    )]
public class EntityDynamicFieldModuleApplicationTestModule : AbpModule
{

}
