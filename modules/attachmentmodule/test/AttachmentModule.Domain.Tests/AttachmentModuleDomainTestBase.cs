using Volo.Abp.Modularity;

namespace AttachmentModule;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class AttachmentModuleDomainTestBase<TStartupModule> : AttachmentModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
