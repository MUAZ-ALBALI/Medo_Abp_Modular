using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(EntityDynamicFieldModuleApplicationModule),
    typeof(EntityDynamicFieldModuleDomainTestModule)
    )]
public class EntityDynamicFieldModuleApplicationTestModule : AbpModule
{

}
