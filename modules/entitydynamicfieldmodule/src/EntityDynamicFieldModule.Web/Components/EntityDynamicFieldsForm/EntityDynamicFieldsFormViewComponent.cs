using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc;

namespace EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsForm;

public class EntityDynamicFieldsFormViewComponent : AbpViewComponent
{
    private readonly IEntityDynamicFieldAppService _entityDynamicFieldAppService;
    private readonly IEntityDynamicFieldsSettingsAppService _entityDynamicFieldsSettingsAppService;

    public EntityDynamicFieldsFormViewComponent(IEntityDynamicFieldAppService entityDynamicFieldAppService,
        IEntityDynamicFieldsSettingsAppService entityDynamicFieldsSettingsAppService)
    {
        _entityDynamicFieldAppService = entityDynamicFieldAppService;
        _entityDynamicFieldsSettingsAppService = entityDynamicFieldsSettingsAppService;
    }

    public virtual async Task<IViewComponentResult> InvokeAsync(string entityName, string entityId, string prefix, DynamicFieldValue dynamicFieldValues)
    {
        var listEnabledSettings = await _entityDynamicFieldsSettingsAppService.GetEnabledsAsync();
        if (!listEnabledSettings.Any(x => x.EntityName == entityName))
            return Content("");

        var list = await _entityDynamicFieldAppService.GetListAsync(new() { EntityName = entityName });

        if (!list.Items.Any())
            return Content("");

        dynamicFieldValues ??= [];
        var model = new EntityDynamicFieldsFormModel
        {
            EntityName = entityName,
            EntityId = entityId,
            Prefix = prefix,
            DynamicFields = list.Items,
            DynamicFieldValues = dynamicFieldValues
        };

        foreach (var item in model.DynamicFields)
        {
            if (!model.DynamicFieldValues.Any(x => x.Key == item.Code))
                model.DynamicFieldValues.Add(item.Code, default);
        }

        return View("~/Components/EntityDynamicFieldsForm/Default.cshtml", model);
    }
}

public class EntityDynamicFieldsFormModel
{
    public string EntityName { get; set; }
    public string EntityId { get; set; }
    public string Prefix { get; set; }

    public IReadOnlyList<EntityDynamicFieldDto> DynamicFields { get; set; }

    public DynamicFieldValue DynamicFieldValues { get; set; }
}
