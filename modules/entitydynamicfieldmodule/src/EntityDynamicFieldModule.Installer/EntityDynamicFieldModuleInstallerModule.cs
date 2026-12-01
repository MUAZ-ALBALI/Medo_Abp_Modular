using BaseModule;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleInstallerModule),
    typeof(AbpVirtualFileSystemModule)
    )]
public class EntityDynamicFieldModuleInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<EntityDynamicFieldModuleInstallerModule>();
        });
    }
}
