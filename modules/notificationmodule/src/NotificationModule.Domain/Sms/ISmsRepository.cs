using BaseModule;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NotificationModule.Sms;

public interface ISmsRepository : IBaseModuleRepository<Sms, Guid>
{
    Task<(List<Sms>, long)> GetListAsync(string filter = null, SmsStatus? status = null, int? maxAttempts = null,
        string sorting = null,
        int maxResultCount = int.MaxValue,
        int skipCount = 0,
        CancellationToken cancellationToken = default);
}
