using BaseModule;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace AttachmentModule.Attachments;

public interface IAttachmentRepository : IBaseModuleRepository<Attachment, Guid>
{
    Task<bool> AnyAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        CancellationToken cancellationToken = default);
    Task<int> CountAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<Attachment> GetFileAsync(Guid id,
        CancellationToken cancellationToken = default);
    Task<Attachment> GetFileAsync(string ownerId, string attachmentOwner,
        CancellationToken cancellationToken = default);

    Task<List<Attachment>> GetListFilesAsync(string ownerId, string[] attachmentOwners,
        CancellationToken cancellationToken = default);

    Task<List<Attachment>> GetPagedListAsync(
        Expression<Func<Attachment, bool>> predicate,
        int skipCount = 0, int maxResultCount = int.MaxValue, string sorting = null,
        CancellationToken cancellationToken = default);

    Task<int> UpdateLastProcessAsync(
        [NotNull] Expression<Func<Attachment, bool>> predicate,
        DateTime? lastProcess,
        CancellationToken cancellationToken = default);
}
