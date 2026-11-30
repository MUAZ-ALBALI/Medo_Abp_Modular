using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AttachmentModule.EntityFrameworkCore;

[ConnectionStringName(AttachmentModuleDbProperties.ConnectionStringName)]
public interface IAttachmentModuleDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
