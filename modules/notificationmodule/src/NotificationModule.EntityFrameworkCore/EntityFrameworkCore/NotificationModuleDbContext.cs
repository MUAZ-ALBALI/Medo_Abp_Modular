using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.EntityFrameworkCore;

[ConnectionStringName(NotificationModuleDbProperties.ConnectionStringName)]
public class NotificationModuleDbContext : AbpDbContext<NotificationModuleDbContext>, INotificationModuleDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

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
