using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(AttachmentModuleApplicationModule),
    typeof(AttachmentModuleDomainTestModule)
    )]
public class AttachmentModuleApplicationTestModule : AbpModule
{

}
