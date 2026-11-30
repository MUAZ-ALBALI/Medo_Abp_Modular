using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace Medo.Web.Public.Pages;

public class IndexModel : MedoPublicPageModel
{
    public void OnGet()
    {

    }

    public async Task OnPostLoginAsync()
    {
        await HttpContext.ChallengeAsync("oidc");
    }
}
