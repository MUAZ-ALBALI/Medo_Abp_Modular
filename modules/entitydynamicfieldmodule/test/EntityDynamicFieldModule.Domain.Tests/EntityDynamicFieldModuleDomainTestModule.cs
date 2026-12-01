using BaseModule;
using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleDomainTestModule),
    typeof(EntityDynamicFieldModuleDomainModule),
    typeof(EntityDynamicFieldModuleTestBaseModule)
)]
public class EntityDynamicFieldModuleDomainTestModule : AbpModule
{

}
