using BaseModule;
using Microsoft.EntityFrameworkCore;
using NotificationModule.Cache;
using NotificationModule.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Caching;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.Notifications;

public class EfCoreNotificationRepository : BaseModuleEfCoreRepository<INotificationModuleDbContext, Notification, Guid>, INotificationRepository
{
    private readonly IDistributedCache<NotificationUnReadCountCacheItem> _distributedCache;
    public EfCoreNotificationRepository(IDbContextProvider<INotificationModuleDbContext> dbContextProvider,
        IDistributedCache<NotificationUnReadCountCacheItem> distributedCache) : base(dbContextProvider)
    {
        _distributedCache = distributedCache;
    }

    public async Task<long> GetUnReadCountAsync(Guid identityUserId, CancellationToken cancellationToken = default)
    {
        var cacheKey = string.Format(NotificationsCacheKey.Notification_UnReadCountByUserId, identityUserId.ToString());

        var cacheItem = await _distributedCache.GetOrAddAsync(cacheKey, async () =>
        {
            var queryable = await GetQueryableAsync();
            var query = queryable
                .Where(x => x.IdentityUserId == identityUserId && !x.IsRead);

            return new NotificationUnReadCountCacheItem { Count = await query.LongCountAsync(GetCancellationToken(cancellationToken)) };
        }, token: GetCancellationToken(cancellationToken));

        return cacheItem.Count;
    }
}
