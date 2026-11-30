using Microsoft.EntityFrameworkCore;
using Volo.Abp;

namespace EntityDynamicFieldModule.EntityFrameworkCore;

public static class EntityDynamicFieldModuleDbContextModelCreatingExtensions
{
    public static void ConfigureEntityDynamicFieldModule(
        this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        /* Configure all entities here. Example:

        builder.Entity<Question>(b =>
        {
            //Configure table & schema name
            b.ToTable(EntityDynamicFieldModuleDbProperties.DbTablePrefix + "Questions", EntityDynamicFieldModuleDbProperties.DbSchema);

            b.ConfigureByConvention();

            //Properties
            b.Property(q => q.Title).IsRequired().HasMaxLength(QuestionConsts.MaxTitleLength);

            //Relations
            b.HasMany(question => question.Tags).WithOne().HasForeignKey(qt => qt.QuestionId);

            //Indexes
            b.HasIndex(q => q.CreationTime);
        });
        */
    }
}
