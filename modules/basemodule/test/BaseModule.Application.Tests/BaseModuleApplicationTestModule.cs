using Volo.Abp.Modularity;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleApplicationModule),
    typeof(BaseModuleDomainTestModule)
    )]
public class BaseModuleApplicationTestModule : AbpModule
{

}
