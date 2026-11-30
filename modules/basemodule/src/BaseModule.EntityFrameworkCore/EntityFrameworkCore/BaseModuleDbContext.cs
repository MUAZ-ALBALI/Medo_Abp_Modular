using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace BaseModule.EntityFrameworkCore;

[ConnectionStringName(BaseModuleDbProperties.ConnectionStringName)]
public class BaseModuleDbContext : AbpDbContext<BaseModuleDbContext>, IBaseModuleDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public BaseModuleDbContext(DbContextOptions<BaseModuleDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureBaseModule();
    }
}
