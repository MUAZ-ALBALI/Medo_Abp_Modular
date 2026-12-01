using System.Collections.Generic;
using System.Text.Json;
using Volo.Abp.Data;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class DynamicFieldValue : Dictionary<string, object>
{
    public static DynamicFieldValue GetDynamicFieldValueProperty(IHasExtraProperties source, DynamicFieldValue defaultValue = default)
    {
        var value = source.GetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName);

        if (value is JsonElement jsonElement)
        {
            var dynamicFieldValue = JsonSerializer.Deserialize<DynamicFieldValue>(jsonElement.GetRawText());

            return dynamicFieldValue;
        }

        return defaultValue;
    }
}
