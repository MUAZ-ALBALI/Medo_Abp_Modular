using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

[ConnectionStringName(EntityDynamicFieldModuleDbProperties.ConnectionStringName)]
public interface IEntityDynamicFieldModuleDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
