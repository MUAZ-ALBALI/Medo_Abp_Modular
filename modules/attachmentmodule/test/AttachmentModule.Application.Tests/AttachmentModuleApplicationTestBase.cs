using Volo.Abp.Modularity;

namespace AttachmentModule;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class AttachmentModuleApplicationTestBase<TStartupModule> : AttachmentModuleTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
