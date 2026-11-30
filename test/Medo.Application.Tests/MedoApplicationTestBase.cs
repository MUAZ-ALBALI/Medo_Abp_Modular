using Volo.Abp.Modularity;

namespace Medo;

public abstract class MedoApplicationTestBase<TStartupModule> : MedoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
