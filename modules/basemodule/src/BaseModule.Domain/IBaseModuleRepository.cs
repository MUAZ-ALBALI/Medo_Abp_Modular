using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace BaseModule;

public interface IBaseModuleRepository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>
{
    Task<TEntity> FindAsync(TKey id, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default);

    Task<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default);

    Task<TEntity> GetAsync(TKey id, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default);

    Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate, bool includeDetails = true, bool includeDeleted = false, CancellationToken cancellationToken = default);
}
