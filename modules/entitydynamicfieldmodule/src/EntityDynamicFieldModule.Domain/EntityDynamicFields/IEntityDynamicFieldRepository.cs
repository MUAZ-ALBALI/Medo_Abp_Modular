using BaseModule;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IEntityDynamicFieldRepository : IBaseModuleRepository<EntityDynamicField, Guid>
{
    Task<EntityDynamicField> GetCachedAsync(string entityName, Guid id, bool includeDeleted = false,
        CancellationToken cancellationToken = default);

    Task<List<EntityDynamicField>> GetCachedListAsync(string entityName, string filter = null, bool includeDeleted = false,
        CancellationToken cancellationToken = default);
}
