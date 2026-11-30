using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Medo.Pages;

[Collection(MedoTestConsts.CollectionDefinitionName)]
public class Index_Tests : MedoWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
