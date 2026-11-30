using System.Threading.Tasks;

namespace Medo.Data;

public interface IMedoDbSchemaMigrator
{
    Task MigrateAsync();
}
