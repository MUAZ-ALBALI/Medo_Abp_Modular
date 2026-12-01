using AttachmentModule.Attachments;
using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleApplicationModule),
    typeof(AttachmentModuleDomainModule),
    typeof(AttachmentModuleApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
    )]
public class AttachmentModuleApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<AttachmentModuleApplicationModule>();
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await context.AddBackgroundWorkerAsync<SyncCloudflareWorker>();
    }
}
