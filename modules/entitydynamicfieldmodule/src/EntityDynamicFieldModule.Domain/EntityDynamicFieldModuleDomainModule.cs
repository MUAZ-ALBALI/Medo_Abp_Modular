using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(EntityDynamicFieldModuleDomainSharedModule)
)]
public class EntityDynamicFieldModuleDomainModule : AbpModule
{

}
