using BaseModule;
using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleDomainTestModule),
    typeof(AttachmentModuleDomainModule),
    typeof(AttachmentModuleTestBaseModule)
)]
public class AttachmentModuleDomainTestModule : AbpModule
{

}
