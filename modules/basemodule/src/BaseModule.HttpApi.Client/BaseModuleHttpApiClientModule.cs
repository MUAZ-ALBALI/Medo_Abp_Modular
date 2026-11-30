using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class BaseModuleHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(BaseModuleApplicationContractsModule).Assembly,
            BaseModuleRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BaseModuleHttpApiClientModule>();
        });

    }
}
