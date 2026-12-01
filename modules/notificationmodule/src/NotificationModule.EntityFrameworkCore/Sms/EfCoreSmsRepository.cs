using BaseModule;
using Microsoft.EntityFrameworkCore;
using NotificationModule.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.Sms;

public class EfCoreSmsRepository : BaseModuleEfCoreRepository<INotificationModuleDbContext, Sms, Guid>, ISmsRepository
{
    public EfCoreSmsRepository(IDbContextProvider<INotificationModuleDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }

    public async Task<(List<Sms>, long)> GetListAsync(string filter = null, SmsStatus? status = null, int? maxAttempts = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default)
    {
        var query = (await GetQueryableAsync()).AsNoTracking()

            .WhereIf(!filter.IsNullOrWhiteSpace(), x =>
                x.PhoneNumber.Contains(filter) ||
                //EF.Functions.ILike(x.Text, $"%{filter}%") ||
                //x.Errors.Any(e => EF.Functions.ILike(e, $"%{filter}%")))
                x.Text.Contains(filter) ||
                x.Errors.Any(e => e.Contains(filter)))

            .WhereIf(status.HasValue, x => x.Status == status)
            .WhereIf(maxAttempts.HasValue, x => x.Attempt <= maxAttempts);

        query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? $"{nameof(Sms.CreationTime)}" : sorting);

        return (await query.PageBy(skipCount, maxResultCount).ToListAsync(GetCancellationToken(cancellationToken)),
            await query.LongCountAsync(GetCancellationToken(cancellationToken)));
    }
}
