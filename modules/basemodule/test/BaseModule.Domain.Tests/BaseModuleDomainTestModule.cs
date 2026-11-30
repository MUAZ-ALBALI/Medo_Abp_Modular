using Volo.Abp.Modularity;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(BaseModuleTestBaseModule)
)]
public class BaseModuleDomainTestModule : AbpModule
{

}
