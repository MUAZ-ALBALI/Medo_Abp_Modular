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

    /// <summary>
    /// Returns the root fields of the entity. Each field carries its whole sub tree in <see cref="EntityDynamicField.Children"/>
    /// (a Repeater can contain Repeaters, so the tree can be several levels deep).
    /// The list is cached per entity name and per <paramref name="includeDeleted"/>, so each cache entry holds only the fields it needs.
    /// </summary>
    public async Task<List<EntityDynamicField>> GetCachedListAsync(string entityName, string filter = null, bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = string.Format(EntityDynamicFieldsCacheKey.EntityDynamicFields, entityName, includeDeleted);

        var items = await _distributedCache.GetOrAddAsync(cacheKey,
            () => GetTreeFromDbAsync(entityName, includeDeleted, GetCancellationToken(cancellationToken)),
            token: GetCancellationToken(cancellationToken));

        if (!filter.IsNullOrEmpty())
        {
            items = [.. items.Where(e => e.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                e.Translations.Any(t => !t.Name.IsNullOrEmpty() && t.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)))];
        }

        return items;
    }

    /// <summary>
    /// Loads every field of the entity in one query and lets EF Core build the tree: with identity resolution,
    /// EF fixes up the <see cref="EntityDynamicField.Children"/> navigation of every loaded field, at any depth.
    /// The soft delete filter runs in the database, so deleted fields are only loaded when asked for.
    /// </summary>
    protected virtual async Task<List<EntityDynamicField>> GetTreeFromDbAsync(string entityName, bool includeDeleted,
        CancellationToken cancellationToken)
    {
        using var softDeleteDispose = includeDeleted ? DataFilter.Disable<ISoftDelete>() : null;

        var allFields = await (await GetQueryableAsync())
            .AsNoTrackingWithIdentityResolution()
            .Where(x => x.EntityName == entityName)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        // A field whose parent was not loaded (for example a parent that is deleted) is left out with it.
        return [.. allFields.Where(x => !x.ParentId.HasValue).OrderBy(x => x.Order)];
    }
}
