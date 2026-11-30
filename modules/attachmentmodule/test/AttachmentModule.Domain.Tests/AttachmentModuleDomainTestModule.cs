using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(AttachmentModuleDomainModule),
    typeof(AttachmentModuleTestBaseModule)
)]
public class AttachmentModuleDomainTestModule : AbpModule
{

}
