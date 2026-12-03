using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using NotificationModule;
using Volo.Abp.Modularity;

namespace Medo;

[DependsOn(
    typeof(MedoApplicationModule),
    typeof(MedoDomainTestModule),
    //Custom For Medo
    typeof(NotificationModuleApplicationTestModule),
    typeof(EntityDynamicFieldModuleApplicationTestModule),
    typeof(BaseModuleApplicationTestModule),
    typeof(AttachmentModuleApplicationTestModule)
)]
public class MedoApplicationTestModule : AbpModule
{

}
