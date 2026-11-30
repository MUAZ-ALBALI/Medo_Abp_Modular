using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(EntityDynamicFieldModuleDomainModule),
    typeof(EntityDynamicFieldModuleTestBaseModule)
)]
public class EntityDynamicFieldModuleDomainTestModule : AbpModule
{

}
