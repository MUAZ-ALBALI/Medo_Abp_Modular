using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore.DistributedEvents;
using Volo.Abp.MultiTenancy;

namespace Medo.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class MedoDbContext : MedoDbContextBase<MedoDbContext>
    //Custom Added
    , IHasEventOutbox
    , IHasEventInbox
{
    public MedoDbContext(DbContextOptions<MedoDbContext> options)
        : base(options)
    {
    }

    //Custom Added
    public DbSet<OutgoingEventRecord> OutgoingEvents { get; set; }
    public DbSet<IncomingEventRecord> IncomingEvents { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.SetMultiTenancySide(MultiTenancySides.Both);

        base.OnModelCreating(builder);

        //Custom Added
        builder.ConfigureEventOutbox();
        builder.ConfigureEventInbox();
    }
}
