using Volo.Abp.Modularity;

namespace Medo;

[DependsOn(
    typeof(MedoApplicationModule),
    typeof(MedoDomainTestModule)
)]
public class MedoApplicationTestModule : AbpModule
{

}
