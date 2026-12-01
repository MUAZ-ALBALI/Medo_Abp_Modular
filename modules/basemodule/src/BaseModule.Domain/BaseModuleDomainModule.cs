using Volo.Abp.Caching;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Commercial.SuiteTemplates;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace BaseModule;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(BaseModuleDomainSharedModule),
    typeof(AbpCachingModule),
    typeof(AbpCachingStackExchangeRedisModule)
)]
public class BaseModuleDomainModule : AbpModule
{

}
