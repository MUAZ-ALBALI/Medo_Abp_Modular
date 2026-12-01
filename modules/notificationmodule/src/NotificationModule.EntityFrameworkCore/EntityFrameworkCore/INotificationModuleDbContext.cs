using Microsoft.EntityFrameworkCore;
using NotificationModule.Notifications;
using NotificationModule.UserDevices;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.EntityFrameworkCore;

[ConnectionStringName(NotificationModuleDbProperties.ConnectionStringName)]
public interface INotificationModuleDbContext : IEfCoreDbContext
{
    DbSet<UserDevice> UserDevice { get; }
    DbSet<Notification> Notification { get; }
    DbSet<Sms.Sms> Sms { get; }
}
