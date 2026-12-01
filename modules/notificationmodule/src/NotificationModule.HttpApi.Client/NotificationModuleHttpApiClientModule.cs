using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleHttpApiClientModule),
    typeof(NotificationModuleApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class NotificationModuleHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(NotificationModuleApplicationContractsModule).Assembly,
            NotificationModuleRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<NotificationModuleHttpApiClientModule>();
        });

    }
}
