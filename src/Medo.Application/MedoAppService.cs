using Medo.Localization;
using Volo.Abp.Application.Services;

namespace Medo;

/* Inherit your application services from this class.
 */
public abstract class MedoAppService : ApplicationService
{
    protected MedoAppService()
    {
        LocalizationResource = typeof(MedoResource);
    }
}
