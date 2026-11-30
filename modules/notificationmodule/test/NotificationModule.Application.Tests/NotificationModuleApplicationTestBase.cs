using Volo.Abp.Modularity;

namespace NotificationModule;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class NotificationModuleApplicationTestBase<TStartupModule> : NotificationModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
