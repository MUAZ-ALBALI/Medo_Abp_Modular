using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace AttachmentModule;

[DependsOn(
    typeof(AttachmentModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class AttachmentModuleApplicationContractsModule : AbpModule
{

}
