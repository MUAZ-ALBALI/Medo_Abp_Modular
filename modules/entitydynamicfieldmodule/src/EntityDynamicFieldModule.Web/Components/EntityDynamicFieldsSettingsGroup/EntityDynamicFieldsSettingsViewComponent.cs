using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsSettingsGroup;

public class EntityDynamicFieldsSettingsGroupViewComponent : AbpViewComponent
{
    private readonly IEntityDynamicFieldsSettingsAppService _entityDynamicFieldsSettingsAppService;

    public EntityDynamicFieldsSettingsGroupViewComponent(IEntityDynamicFieldsSettingsAppService entityDynamicFieldsSettingsAppService)
    {
        _entityDynamicFieldsSettingsAppService = entityDynamicFieldsSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync()
    {
        var entityDynamicFieldsSettings = await _entityDynamicFieldsSettingsAppService.GetAsync();
        return View("~/Components/EntityDynamicFieldsSettingsGroup/Default.cshtml", entityDynamicFieldsSettings);
    }
}
