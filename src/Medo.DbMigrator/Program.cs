using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using System;
using System.Threading.Tasks;

namespace Medo.DbMigrator;

class Program
{
    static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Volo.Abp", LogEventLevel.Warning)
#if DEBUG
                .MinimumLevel.Override("Medo", LogEventLevel.Debug)
#else
                .MinimumLevel.Override("Medo", LogEventLevel.Information)
#endif
                .Enrich.FromLogContext()
            //Custom For Medo
#if DEBUG
            .WriteTo.Async(c => c.File($"Logs/logs-migrator-.log", rollingInterval: RollingInterval.Day, retainedFileTimeLimit: TimeSpan.FromDays(10)))
#else
            .WriteTo.Async(c => c.File($"/app-logs/migrator/migrator-.log", rollingInterval: RollingInterval.Day, retainedFileTimeLimit: TimeSpan.FromDays(30)))
#endif
            .WriteTo.Async(c => c.Console())
            .CreateLogger();

        await CreateHostBuilder(args).RunConsoleAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .AddAppSettingsSecretsJson()
            .ConfigureLogging((context, logging) => logging.ClearProviders())
            .ConfigureServices((hostContext, services) =>
            {
                services.AddHostedService<DbMigratorHostedService>();
            });
}
