using BaseModule;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Volo.Abp.Commercial.SuiteTemplates;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(NotificationModuleDomainSharedModule)
)]
public class NotificationModuleDomainModule : AbpModule
{

}
