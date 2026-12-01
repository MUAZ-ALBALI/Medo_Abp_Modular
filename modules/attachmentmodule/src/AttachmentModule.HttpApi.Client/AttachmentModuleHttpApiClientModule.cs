using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleHttpApiClientModule),
    typeof(AttachmentModuleApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class AttachmentModuleHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(AttachmentModuleApplicationContractsModule).Assembly,
            AttachmentModuleRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<AttachmentModuleHttpApiClientModule>();
        });

    }
}
