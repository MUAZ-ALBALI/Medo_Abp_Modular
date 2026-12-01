using Microsoft.EntityFrameworkCore;
using NotificationModule.Notifications;
using NotificationModule.UserDevices;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.EntityFrameworkCore;

[ConnectionStringName(NotificationModuleDbProperties.ConnectionStringName)]
public class NotificationModuleDbContext : AbpDbContext<NotificationModuleDbContext>, INotificationModuleDbContext
{
    public DbSet<UserDevice> UserDevice { get; set; }
    public DbSet<Notification> Notification { get; set; }
    public DbSet<Sms.Sms> Sms { get; set; }

    public NotificationModuleDbContext(DbContextOptions<NotificationModuleDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureNotificationModule();
    }
}
