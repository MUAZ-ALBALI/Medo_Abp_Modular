using Medo.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace Medo.Web.Controllers;

//Custom For Medo

[Route("/mini-profiler")]
public class MiniProfilerController : AbpControllerBase
{
    public MiniProfilerController()
    {
        LocalizationResource = typeof(MedoResource);
    }

    [HttpGet("enable")]
    public async Task<IActionResult> EnableAsync(string returnUrl = "")
    {
        if (Request.Cookies.ContainsKey("EnableMiniProfiler"))
            Response.Cookies.Delete("EnableMiniProfiler");
        else
            Response.Cookies.Append("EnableMiniProfiler", "true", new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddHours(1),
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Lax
            });

        return await Task.FromResult(Redirect(GetRedirectUrl(returnUrl)));
    }

    protected string GetRedirectUrl(string returnUrl)
    {
        if (returnUrl.IsNullOrWhiteSpace())
        {
            return "~/";
        }

        if (Url.IsLocalUrl(returnUrl))
        {
            return returnUrl;
        }

        return "~/";
    }
}