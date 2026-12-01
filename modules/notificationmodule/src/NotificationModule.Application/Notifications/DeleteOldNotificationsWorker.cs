using Hangfire;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.BackgroundWorkers.Hangfire;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace NotificationModule.Notifications;

public class DeleteOldNotificationsWorker : HangfireBackgroundWorkerBase
{
    private readonly IClock _clock;
    private readonly INotificationRepository _notificationRepository;
    private readonly ITenantStore _tenantStore;
    private readonly ICurrentTenant _currentTenant;

    public DeleteOldNotificationsWorker(
        IClock clock,
        INotificationRepository notificationRepository,
        ITenantStore tenantStore,
        ICurrentTenant currentTenant)
    {
        Queue = "notifications";
        CronExpression = Cron.Daily();
        RecurringJobId = nameof(DeleteOldNotificationsWorker);

        _clock = clock;
        _notificationRepository = notificationRepository;
        _tenantStore = tenantStore;
        _currentTenant = currentTenant;
    }

    public override async Task DoWorkAsync(CancellationToken cancellationToken = default)
    {
        var tenants = (await _tenantStore.GetListAsync()).Where(x => x.IsActive).Select(x => (x?.Id, x.Name)).ToList();
        tenants.Insert(0, (null, null));

        foreach (var (tenantId, tenantName) in tenants)
        {
            using var tenantDispose = _currentTenant.Change(tenantId, tenantName);

            using var uow = LazyServiceProvider.LazyGetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true, isTransactional: true);

            Logger.LogInformation($"{nameof(DeleteOldNotificationsWorker)} will delete old notifications. for{(tenantId.HasValue ? " Tenant: " + tenantName : "Host")}, Id: {tenantId}.");

            var oldDate = _clock.Now.Date.AddMonths(-1);

            await _notificationRepository.DeleteDirectAsync(notification => notification.CreationTime < oldDate, cancellationToken);

            Logger.LogInformation($"{nameof(DeleteOldNotificationsWorker)} has finished deleting old notifications. for{(tenantId.HasValue ? " Tenant: " + tenantName : "")}, Id: {tenantId}.");

            await uow.SaveChangesAsync(cancellationToken);
            await uow.CompleteAsync(cancellationToken);
        }
    }
}
