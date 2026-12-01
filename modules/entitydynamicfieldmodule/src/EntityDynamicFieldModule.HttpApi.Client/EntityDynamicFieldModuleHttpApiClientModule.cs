using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleHttpApiClientModule),
    typeof(EntityDynamicFieldModuleApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class EntityDynamicFieldModuleHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(EntityDynamicFieldModuleApplicationContractsModule).Assembly,
            EntityDynamicFieldModuleRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<EntityDynamicFieldModuleHttpApiClientModule>();
        });

    }
}
