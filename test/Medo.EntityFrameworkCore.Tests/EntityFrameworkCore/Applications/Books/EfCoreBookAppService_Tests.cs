using Medo.Books;
using Xunit;

namespace Medo.EntityFrameworkCore.Applications.Books;

[Collection(MedoTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<MedoEntityFrameworkCoreTestModule>
{

}