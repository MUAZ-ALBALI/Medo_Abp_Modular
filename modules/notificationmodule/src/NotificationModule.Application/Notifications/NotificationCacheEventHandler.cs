using System.Threading.Tasks;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace NotificationModule.Notifications;

public class NotificationCacheEventHandler :
    ILocalEventHandler<EntityChangedEventData<Notification>>,
    ITransientDependency
{
    private readonly IDistributedCache<NotificationUnReadCountCacheItem> _distributedCache;
    private readonly ICurrentTenant CurrentTenant;
    public NotificationCacheEventHandler(
        IDistributedCache<NotificationUnReadCountCacheItem> distributedCache, ICurrentTenant currentTenant)
    {
        _distributedCache = distributedCache;
        CurrentTenant = currentTenant;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityChangedEventData<Notification> eventData)
    {
        using (CurrentTenant.Change(eventData.Entity.TenantId))
        {
            await _distributedCache.RemoveManyAsync(eventData.Entity.CacheKeys);
        }
    }
}
