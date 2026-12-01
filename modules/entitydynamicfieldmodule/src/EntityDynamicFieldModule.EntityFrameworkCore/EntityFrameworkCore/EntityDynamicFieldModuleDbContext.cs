using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

[ConnectionStringName(EntityDynamicFieldModuleDbProperties.ConnectionStringName)]
public class EntityDynamicFieldModuleDbContext : AbpDbContext<EntityDynamicFieldModuleDbContext>, IEntityDynamicFieldModuleDbContext
{
    public DbSet<EntityDynamicField> EntityDynamicField { get; set; }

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
