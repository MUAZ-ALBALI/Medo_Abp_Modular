using Volo.Abp.Modularity;

namespace Medo;

/* Inherit from this class for your domain layer tests. */
public abstract class MedoDomainTestBase<TStartupModule> : MedoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
