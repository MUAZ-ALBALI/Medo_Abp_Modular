using Medo.Samples;
using Xunit;

namespace Medo.EntityFrameworkCore.Applications;

[Collection(MedoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<MedoEntityFrameworkCoreTestModule>
{

}
