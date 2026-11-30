using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Volo.Abp.Commercial.SuiteTemplates;

namespace AttachmentModule;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(AttachmentModuleDomainSharedModule)
)]
public class AttachmentModuleDomainModule : AbpModule
{

}
