using AttachmentModule.Cache;
using AttachmentModule.EntityFrameworkCore;
using BaseModule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Caching;
using Volo.Abp.EntityFrameworkCore;

namespace AttachmentModule.Attachments;

public class EfCoreAttachmentRepository : BaseModuleEfCoreRepository<AttachmentModuleDbContext, Attachment, Guid>, IAttachmentRepository
{
    private readonly IDistributedCache<List<Attachment>> _listAttachmentCache;
    private readonly IDistributedCache<Attachment> _singleAttachmentCache;

    public EfCoreAttachmentRepository(IDbContextProvider<AttachmentModuleDbContext> dbContextProvider,
        IDistributedCache<List<Attachment>> listAttachmentCache,
        IDistributedCache<Attachment> singleAttachmentCache) : base(dbContextProvider)
    {
        _listAttachmentCache = listAttachmentCache;
        _singleAttachmentCache = singleAttachmentCache;
    }

    public async Task<bool> AnyAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AsNoTracking()
            .Where(predicate)
            .AnyAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> CountAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AsNoTracking()
            .Where(predicate)
            .CountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<Attachment> GetFileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return null;

        var cacheKey = string.Format(AttachmentsCacheKey.AttachmentById, id.ToString());
        var item = await _singleAttachmentCache.GetOrAddAsync(cacheKey, async () =>
        {
            return await FindAsync(x => x.Id == id, cancellationToken: GetCancellationToken(cancellationToken));
        }, token: GetCancellationToken(cancellationToken));

        return item;
    }

    public async Task<Attachment> GetFileAsync(string ownerId, string attachmentOwner, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ownerId) || ownerId == "0" || ownerId == Guid.Empty.ToString())
            return null;

        var cacheKey = string.Format(AttachmentsCacheKey.Attachment, attachmentOwner, ownerId);
        var item = await _singleAttachmentCache.GetOrAddAsync(cacheKey, async () =>
        {
            return await FindAsync(x => x.OwnerId == ownerId && x.AttachmentOwner == attachmentOwner, cancellationToken: GetCancellationToken(cancellationToken));
        }, token: GetCancellationToken(cancellationToken));

        return item;
    }

    public async Task<List<Attachment>> GetListFilesAsync(string ownerId, string[] attachmentOwners, CancellationToken cancellationToken = default)
    {
        if (attachmentOwners == null || attachmentOwners.Length == 0 ||
            string.IsNullOrWhiteSpace(ownerId) || ownerId == "0" || ownerId == Guid.Empty.ToString())
            return null;

        var list = new List<Attachment>();
        foreach (var attachmentOwner in attachmentOwners)
        {
            var cacheKey = string.Format(AttachmentsCacheKey.Attachments, attachmentOwner, ownerId);
            list.AddRange(await _listAttachmentCache.GetOrAddAsync(cacheKey, async () =>
            {
                return await (await GetQueryableAsync()).AsNoTracking()
                    .Where(x => x.OwnerId == ownerId && attachmentOwners.Contains(x.AttachmentOwner))
                    .ToListAsync(GetCancellationToken(cancellationToken));
            }, token: GetCancellationToken(cancellationToken)));
        }

        return list;
    }

    public async Task<List<Attachment>> GetPagedListAsync(
        Expression<Func<Attachment, bool>> predicate,
        int skipCount = 0, int maxResultCount = int.MaxValue, string sorting = null,
        CancellationToken cancellationToken = default)
    {
        var queryable = await GetQueryableAsync();

        return await queryable.AsNoTracking()
            .Where(predicate)
            .OrderBy(x => !sorting.IsNullOrWhiteSpace() ? sorting : nameof(Attachment.CreationTime))
            .PageBy(skipCount, maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> UpdateLastProcessAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        DateTime? lastProcess,
        CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AsNoTracking()
            .Where(predicate)
            .ExecuteUpdateAsync(setter => setter
                .SetProperty(x => x.LastProcess, lastProcess),
                GetCancellationToken(cancellationToken));
    }
}
