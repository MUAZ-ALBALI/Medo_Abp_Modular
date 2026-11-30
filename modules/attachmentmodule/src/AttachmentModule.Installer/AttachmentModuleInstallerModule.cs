using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace AttachmentModule;

[DependsOn(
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
