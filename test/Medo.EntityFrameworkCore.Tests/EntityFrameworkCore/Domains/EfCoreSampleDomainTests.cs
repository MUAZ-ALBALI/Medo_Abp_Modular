using Medo.Samples;
using Xunit;

namespace Medo.EntityFrameworkCore.Domains;

[Collection(MedoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<MedoEntityFrameworkCoreTestModule>
{

}
