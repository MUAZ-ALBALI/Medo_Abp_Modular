using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Medo.Web.HealthChecks;

public class ThreadPoolHealthCheckOptions
{
    public TimeSpan DegradedQueueDelay { get; set; } = TimeSpan.FromMilliseconds(500);
    public TimeSpan UnhealthyQueueDelay { get; set; } = TimeSpan.FromSeconds(3);
}

public class ThreadPoolHealthCheck : IHealthCheck, ITransientDependency
{
    private readonly ThreadPoolHealthCheckOptions _options;

    public ThreadPoolHealthCheck(IOptions<ThreadPoolHealthCheckOptions> options)
    {
        _options = options.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Snapshot before awaiting, so the numbers reflect the state we are probing.
        ThreadPool.GetAvailableThreads(out var workersFree, out var ioFree);
        ThreadPool.GetMaxThreads(out var workersMax, out var ioMax);
        ThreadPool.GetMinThreads(out var workersMin, out var ioMin);
        var threadCount = ThreadPool.ThreadCount;
        var pendingItems = ThreadPool.PendingWorkItemCount;

        var queueDelay = await MeasureQueueDelayAsync(cancellationToken);

        var data = new Dictionary<string, object>
        {
            ["queueDelayMs"] = queueDelay.TotalMilliseconds,
            ["pendingWorkItems"] = pendingItems,
            ["threadCount"] = threadCount,
            ["workersInUse"] = workersMax - workersFree,
            ["workersMin"] = workersMin,
            ["workersMax"] = workersMax,
            ["ioInUse"] = ioMax - ioFree,
            ["ioMin"] = ioMin,
            ["ioMax"] = ioMax,
            ["gcMemoryMb"] = GC.GetTotalMemory(forceFullCollection: false) / 1024 / 1024
        };

        var status =
            queueDelay >= _options.UnhealthyQueueDelay ? context.Registration.FailureStatus :
            queueDelay >= _options.DegradedQueueDelay ? HealthStatus.Degraded :
            HealthStatus.Healthy;

        var description =
            $"Queue delay {queueDelay.TotalMilliseconds:F0} ms, " +
            $"{pendingItems} pending items, {threadCount} threads (min {workersMin})";

        return new HealthCheckResult(status, description, data: data);
    }

    private static Task<TimeSpan> MeasureQueueDelayAsync(CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<TimeSpan>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var start = Stopwatch.GetTimestamp();

        // preferLocal: false is deliberate. Task.Run from a pool thread uses that thread's
        // local queue, which would bypass the global backlog we want to measure.
        ThreadPool.UnsafeQueueUserWorkItem(
            state => state.tcs.TrySetResult(Stopwatch.GetElapsedTime(state.start)),
            (tcs, start),
            preferLocal: false);

        return tcs.Task.WaitAsync(cancellationToken);
    }
}
