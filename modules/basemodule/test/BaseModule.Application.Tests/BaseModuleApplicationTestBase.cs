using Volo.Abp.Modularity;

namespace BaseModule;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class BaseModuleApplicationTestBase<TStartupModule> : BaseModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
