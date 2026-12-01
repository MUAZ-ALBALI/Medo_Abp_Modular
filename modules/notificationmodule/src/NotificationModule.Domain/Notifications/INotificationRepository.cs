using BaseModule;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NotificationModule.Notifications;

public interface INotificationRepository : IBaseModuleRepository<Notification, Guid>
{
    Task<long> GetUnReadCountAsync(Guid identityUserId, CancellationToken cancellationToken = default);
}
