using Xunit;

namespace Medo.EntityFrameworkCore;

[CollectionDefinition(MedoTestConsts.CollectionDefinitionName)]
public class MedoEntityFrameworkCoreCollection : ICollectionFixture<MedoEntityFrameworkCoreFixture>
{

}
