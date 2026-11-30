using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class EntityDynamicFieldModuleApplicationTestBase<TStartupModule> : EntityDynamicFieldModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
