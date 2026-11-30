using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class EntityDynamicFieldModuleDomainTestBase<TStartupModule> : EntityDynamicFieldModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
