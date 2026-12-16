using System;
using System.Collections.Generic;
using System.Text.Json;
using Volo.Abp.Data;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class DynamicFieldValue : Dictionary<string, object>
{
    public static List<DynamicFieldValue> DeserializeList(object value)
    {
        if (value is null)
            return [];

        if (value is JsonElement jsonElement)
        {
            if (jsonElement.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                return [];

            if (jsonElement.ValueKind != JsonValueKind.Array)
                throw new JsonException("The repeater value must be a JSON array.");

            return JsonSerializer.Deserialize<List<DynamicFieldValue>>(jsonElement.GetRawText()) ?? [];
        }

        if (value is string json)
        {
            if (json.IsNullOrWhiteSpace())
                return [];

            return JsonSerializer.Deserialize<List<DynamicFieldValue>>(json) ?? [];
        }

        if (value is IEnumerable<DynamicFieldValue> values)
            return [.. values];

        throw new JsonException("The repeater value must be a JSON array.");
    }

    public static DynamicFieldValue GetDynamicFieldValueProperty(IHasExtraProperties source, DynamicFieldValue defaultValue = default)
    {
        if (source.GetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName) is JsonElement jsonElement)
            return JsonSerializer.Deserialize<DynamicFieldValue>(jsonElement.GetRawText());

        return defaultValue;
    }
}
