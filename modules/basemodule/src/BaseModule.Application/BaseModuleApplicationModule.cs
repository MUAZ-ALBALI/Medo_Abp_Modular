using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Application;
using Volo.Abp.BackgroundJobs.Hangfire;
using Volo.Abp.BackgroundWorkers.Hangfire;
using Volo.Abp.Hangfire;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace BaseModule;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(BaseModuleApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule),
    typeof(AbpBackgroundJobsHangfireModule),
    typeof(AbpBackgroundWorkersHangfireModule)
    )]
public class BaseModuleApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        context.Services.AddMapperlyObjectMapper<BaseModuleApplicationModule>();

        ConfigureHangfire(context, configuration);
    }

    private void ConfigureHangfire(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddHangfire(config =>
        {
            config.UsePostgreSqlStorage(option =>
            {
                option.UseNpgsqlConnection(configuration.GetConnectionString("Hangfire"));
            });
        });

        Configure<AbpHangfireOptions>(options =>
        {
            options.ServerOptions = options?.ServerOptions ?? new BackgroundJobServerOptions();
            options.ServerOptions.WorkerCount = configuration.GetValue<int>("Hangfire:WorkerCount");
            options.ServerOptions.Queues = configuration.GetSection("Hangfire:Queues").Get<string[]>();
        });
    }
}
