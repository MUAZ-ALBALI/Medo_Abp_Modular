using EntityDynamicFieldModule.EntityDynamicFields;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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
        var model = EntityDynamicFieldsFormModel.Create(
            entityName,
            entityId,
            prefix,
            list.Items,
            dynamicFieldValues);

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

    public Dictionary<string, List<DynamicFieldValue>> RepeaterValues { get; set; }

    public static EntityDynamicFieldsFormModel Create(
        string entityName,
        string entityId,
        string prefix,
        IReadOnlyList<EntityDynamicFieldDto> dynamicFields,
        DynamicFieldValue dynamicFieldValues)
    {
        var model = new EntityDynamicFieldsFormModel
        {
            EntityName = entityName,
            EntityId = entityId,
            Prefix = prefix,
            DynamicFields = dynamicFields,
            DynamicFieldValues = dynamicFieldValues ?? [],
            RepeaterValues = []
        };

        foreach (var item in dynamicFields)
        {
            if (item.DynamicFieldType == RepeaterDynamicFieldTypeProviderKey.Name)
            {
                var sections = DynamicFieldValue.DeserializeList(
                    model.DynamicFieldValues.TryGetValue(item.Code, out var value) ? value : null);

                model.RepeaterValues[item.Code] = sections;
                model.DynamicFieldValues[item.Code] = JsonSerializer.Serialize(sections);
            }
            else if (!model.DynamicFieldValues.ContainsKey(item.Code))
            {
                model.DynamicFieldValues.Add(item.Code, default);
            }
        }

        return model;
    }
}
