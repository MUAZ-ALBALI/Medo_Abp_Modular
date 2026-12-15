using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

public static class EntityDynamicFieldModuleDbContextModelCreatingExtensions
{
    public static void ConfigureEntityDynamicFieldModule(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<EntityDynamicField>(b =>
        {
            b.ToTable(EntityDynamicFieldModuleDbProperties.DbTablePrefix + nameof(EntityDynamicField), EntityDynamicFieldModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(x => x.TenantId);

            b.HasIndex(x => x.EntityName);

            b.HasOne<EntityDynamicField>().WithMany(x => x.Children).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Cascade);

            b.ComplexCollection(x => x.Translations, option =>
            {
                option.ToJson();
            });

            b.ComplexCollection(x => x.DynamicFieldOptions, option =>
            {
                option.ToJson();
                option.ComplexCollection(x => x.Translations);
            });
        });
    }
}
