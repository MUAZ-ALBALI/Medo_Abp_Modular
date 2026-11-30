using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace NotificationModule;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class NotificationModuleInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<NotificationModuleInstallerModule>();
        });
    }
}
