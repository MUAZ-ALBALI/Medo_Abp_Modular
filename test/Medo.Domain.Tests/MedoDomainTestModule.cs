using Volo.Abp.Modularity;

namespace Medo;

[DependsOn(
    typeof(MedoDomainModule),
    typeof(MedoTestBaseModule)
)]
public class MedoDomainTestModule : AbpModule
{

}
