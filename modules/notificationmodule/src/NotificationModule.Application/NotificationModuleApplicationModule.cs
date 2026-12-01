using BaseModule;
using Microsoft.Extensions.DependencyInjection;
using NotificationModule.Notifications;
using NotificationModule.Sms;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleApplicationModule),
    typeof(NotificationModuleDomainModule),
    typeof(NotificationModuleApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
    )]
public class NotificationModuleApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<NotificationModuleApplicationModule>();
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await context.AddBackgroundWorkerAsync<DeleteOldNotificationsWorker>();
        await context.AddBackgroundWorkerAsync<ReSendSmsWorker>();
    }
}
