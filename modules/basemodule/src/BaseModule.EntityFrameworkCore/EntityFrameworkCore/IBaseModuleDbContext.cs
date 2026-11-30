using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BaseModule.EntityFrameworkCore;

[ConnectionStringName(BaseModuleDbProperties.ConnectionStringName)]
public interface IBaseModuleDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
