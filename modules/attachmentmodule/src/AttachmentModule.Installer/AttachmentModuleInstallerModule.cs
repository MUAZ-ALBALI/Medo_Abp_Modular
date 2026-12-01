using BaseModule;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleInstallerModule),
    typeof(AbpVirtualFileSystemModule)
    )]
public class AttachmentModuleInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<AttachmentModuleInstallerModule>();
        });
    }
}
