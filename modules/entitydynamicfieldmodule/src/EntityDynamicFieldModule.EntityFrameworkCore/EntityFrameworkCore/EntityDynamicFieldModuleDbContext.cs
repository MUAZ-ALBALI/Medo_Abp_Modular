using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

[ConnectionStringName(EntityDynamicFieldModuleDbProperties.ConnectionStringName)]
public class EntityDynamicFieldModuleDbContext : AbpDbContext<EntityDynamicFieldModuleDbContext>, IEntityDynamicFieldModuleDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public EntityDynamicFieldModuleDbContext(DbContextOptions<EntityDynamicFieldModuleDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureEntityDynamicFieldModule();
    }
}
