using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Medo.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class MedoDbContext : MedoDbContextBase<MedoDbContext>
{
    public MedoDbContext(DbContextOptions<MedoDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.SetMultiTenancySide(MultiTenancySides.Both);

        base.OnModelCreating(builder);
    }
}
