using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Medo.Data;

/* This is used if database provider does't define
 * IMedoDbSchemaMigrator implementation.
 */
public class NullMedoDbSchemaMigrator : IMedoDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
