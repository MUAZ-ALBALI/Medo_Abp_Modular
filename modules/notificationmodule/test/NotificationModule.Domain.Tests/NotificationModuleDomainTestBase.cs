using Volo.Abp.Modularity;

namespace NotificationModule;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class NotificationModuleDomainTestBase<TStartupModule> : NotificationModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
