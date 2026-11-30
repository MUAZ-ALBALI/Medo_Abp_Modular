using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using Medo.Localization;

namespace Medo.Web.Public;

[Dependency(ReplaceServices = true)]
public class MedoBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<MedoResource> _localizer;

    public MedoBrandingProvider(IStringLocalizer<MedoResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];

    public override string? LogoUrl => "~/images/logo/leptonx/logo-dark.svg";

    public override string? LogoReverseUrl => "~/images/logo/leptonx/logo-light.svg";

    public override string? LogoIconUrl => "~/images/logo/leptonx/icon.svg";
}
