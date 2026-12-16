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

    /// <summary>
    /// Sections of each Repeater field, by field code. A section is one <see cref="DynamicFieldValue"/> keyed by the child codes.
    /// The _Repeater partial renders every section with a model made by <see cref="Create"/>, so nested Repeaters work the same way.
    /// </summary>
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
                List<DynamicFieldValue> sections;
                try
                {
                    sections = DynamicFieldValue.DeserializeList(
                        model.DynamicFieldValues.TryGetValue(item.Code, out var value) ? value : null);
                }
                catch (JsonException)
                {
                    // A malformed posted value (e.g. the form shown again after a failed save) must not break the page.
                    sections = [];
                }

                // "[null]" is not a valid section either.
                sections.RemoveAll(x => x is null);

                model.RepeaterValues[item.Code] = sections;
                model.DynamicFieldValues[item.Code] = JsonSerializer.Serialize(sections);
            }
            else if (!model.DynamicFieldValues.TryGetValue(item.Code, out var value))
            {
                model.DynamicFieldValues.Add(item.Code, default);
            }
            else
            {
                // Values read back from a Repeater section are JsonElements; the field partials expect plain values.
                model.DynamicFieldValues[item.Code] = NormalizeValue(value);
            }
        }

        return model;
    }

    private static object NormalizeValue(object value)
    {
        if (value is not JsonElement element)
            return value;

        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            _ => element.GetRawText()
        };
    }
}
