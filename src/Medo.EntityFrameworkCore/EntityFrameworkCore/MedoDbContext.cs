using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore.DistributedEvents;
using Volo.Abp.MultiTenancy;

namespace Medo.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class MedoDbContext : MedoDbContextBase<MedoDbContext>
    //Custom For Medo
    , IHasEventOutbox
    , IHasEventInbox
{
    public MedoDbContext(DbContextOptions<MedoDbContext> options)
        : base(options)
    {
    }

    //Custom For Medo
    public DbSet<OutgoingEventRecord> OutgoingEvents { get; set; }
    public DbSet<IncomingEventRecord> IncomingEvents { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.SetMultiTenancySide(MultiTenancySides.Both);

        base.OnModelCreating(builder);

        //Custom For Medo
        builder.ConfigureEventOutbox();
        builder.ConfigureEventInbox();
    }
}
