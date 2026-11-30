using Medo.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Medo.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class MedoController : AbpControllerBase
{
    protected MedoController()
    {
        LocalizationResource = typeof(MedoResource);
    }
}
