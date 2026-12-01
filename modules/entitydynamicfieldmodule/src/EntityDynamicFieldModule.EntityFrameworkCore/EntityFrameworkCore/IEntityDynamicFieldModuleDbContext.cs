using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

[ConnectionStringName(EntityDynamicFieldModuleDbProperties.ConnectionStringName)]
public interface IEntityDynamicFieldModuleDbContext : IEfCoreDbContext
{
    DbSet<EntityDynamicField> EntityDynamicField { get; set; }
}
