using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.EntityFrameworkCore;

[ConnectionStringName(NotificationModuleDbProperties.ConnectionStringName)]
public interface INotificationModuleDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
