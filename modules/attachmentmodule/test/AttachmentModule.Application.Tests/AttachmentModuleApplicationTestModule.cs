using BaseModule;
using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleApplicationTestModule),
    typeof(AttachmentModuleApplicationModule),
    typeof(AttachmentModuleDomainTestModule)
    )]
public class AttachmentModuleApplicationTestModule : AbpModule
{

}
