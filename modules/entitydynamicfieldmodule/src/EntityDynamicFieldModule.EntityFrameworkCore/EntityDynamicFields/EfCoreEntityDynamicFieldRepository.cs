using BaseModule;
using EntityDynamicFieldModule.Cache;
using EntityDynamicFieldModule.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Caching;
using Volo.Abp.EntityFrameworkCore;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EfCoreEntityDynamicFieldRepository : BaseModuleEfCoreRepository<EntityDynamicFieldModuleDbContext, EntityDynamicField, Guid>, IEntityDynamicFieldRepository
{
    private readonly IDistributedCache<List<EntityDynamicField>> _distributedCache;
    public EfCoreEntityDynamicFieldRepository(IDbContextProvider<EntityDynamicFieldModuleDbContext> dbContextProvider,
        IDistributedCache<List<EntityDynamicField>> distributedCache)
        : base(dbContextProvider)
    {
        _distributedCache = distributedCache;
    }

    public async Task<EntityDynamicField> GetCachedAsync(string entityName, Guid id, bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        return (await GetCachedListAsync(entityName, includeDeleted: includeDeleted,
            cancellationToken: GetCancellationToken(cancellationToken)))
            .FirstOrDefault(e => e.Id == id);
    }

    public async Task<List<EntityDynamicField>> GetCachedListAsync(string entityName, string filter = null, bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var items = await _distributedCache.GetOrAddAsync(string.Format(EntityDynamicFieldsCacheKey.EntityDynamicFields, entityName), async () =>
        {
            using var softDeleteDispose = DataFilter.Disable<ISoftDelete>();

            return await (await GetQueryableAsync()).AsNoTracking()
                .Include(x => x.Children.OrderBy(x => x.Order))
                .Where(x => !x.ParentId.HasValue)
                .Where(x => x.EntityName == entityName)
                .OrderBy(x => x.Order)
                .ToListAsync(GetCancellationToken(cancellationToken));
        }, token: GetCancellationToken(cancellationToken));

        items = [.. items
            .WhereIf(!includeDeleted, e => !e.IsDeleted)
            .WhereIf(!filter.IsNullOrEmpty(), e => e.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                e.Translations.Any(t => !t.Name.IsNullOrEmpty() && t.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)))
            ];

        items.ForEach(x =>
        {
            x.Children.RemoveAll(x => !includeDeleted && x.IsDeleted == true);
        });

        return items;
    }
}
