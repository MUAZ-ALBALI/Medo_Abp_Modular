using Volo.Abp.Modularity;

namespace BaseModule;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class BaseModuleDomainTestBase<TStartupModule> : BaseModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
