using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using NotificationModule;
using Volo.Abp.Modularity;

namespace Medo;

[DependsOn(
    typeof(MedoDomainModule),
    typeof(MedoTestBaseModule),
    //Custom For Medo
    typeof(NotificationModuleDomainTestModule),
    typeof(EntityDynamicFieldModuleDomainTestModule),
    typeof(BaseModuleDomainTestModule),
    typeof(AttachmentModuleDomainTestModule)
)]
public class MedoDomainTestModule : AbpModule
{

}
