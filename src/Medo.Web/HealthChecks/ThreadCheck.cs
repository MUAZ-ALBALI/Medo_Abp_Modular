using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Medo.Web.HealthChecks;

public class ThreadCheck : IHealthCheck, ITransientDependency
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            ThreadPool.GetAvailableThreads(out var workers, out var io);
            ThreadPool.GetMaxThreads(out var maxWorkers, out var maxIo);
            ThreadPool.GetMinThreads(out var minWorkers, out var minIo);

            return HealthCheckResult.Healthy($"ThreadPool = | " +
                $"workersInUse = {maxWorkers - workers} | " +
                $"workersFree = {workers} | " +
                $"workersMin = {minWorkers} | " +
                $"workersMax = {maxWorkers} | " +
                $"ioInUse = {maxIo - io} | " +
                $"ioFree = {io} | " +
                $"........ | " +
                $"gcMemoryMb = {GC.GetTotalMemory(false) / 1024 / 1024} | " +
                $"UtcNow = {DateTime.UtcNow}");
        }
        catch (Exception e)
        {
            return HealthCheckResult.Unhealthy($"Error when trying to get database record. ", e);
        }
    }
}
