using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace BaseModule;

public class BaseModuleEfCoreRepository<TDbContext, TEntity, TKey> : EfCoreRepository<TDbContext, TEntity, TKey>,
IEfCoreRepository<TEntity, TKey>,
IBaseModuleRepository<TEntity, TKey>
where TDbContext : IEfCoreDbContext
where TEntity : class, IEntity<TKey>
{
    public BaseModuleEfCoreRepository(IDbContextProvider<TDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }

    public virtual async Task<TEntity> FindAsync(TKey id, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        using var softDeleteDispose = includeDeleted ? DataFilter.Disable<ISoftDelete>() : default;

        return await base.FindAsync(id, includeDetails: includeDetails, cancellationToken: GetCancellationToken(cancellationToken));
    }

    public virtual async Task<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        using var softDeleteDispose = includeDeleted ? DataFilter.Disable<ISoftDelete>() : default;

        return await base.FindAsync(predicate, includeDetails: includeDetails, cancellationToken: GetCancellationToken(cancellationToken));
    }

    public virtual async Task<TEntity> GetAsync(TKey id, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        using var softDeleteDispose = includeDeleted ? DataFilter.Disable<ISoftDelete>() : default;

        return await base.GetAsync(id, includeDetails: includeDetails, cancellationToken: GetCancellationToken(cancellationToken));
    }

    public virtual async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        using var softDeleteDispose = includeDeleted ? DataFilter.Disable<ISoftDelete>() : default;

        return await base.GetAsync(predicate, includeDetails: includeDetails, cancellationToken: GetCancellationToken(cancellationToken));
    }
}
