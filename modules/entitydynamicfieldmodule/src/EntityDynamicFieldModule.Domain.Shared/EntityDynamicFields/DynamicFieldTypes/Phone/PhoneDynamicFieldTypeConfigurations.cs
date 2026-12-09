using JetBrains.Annotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Phone;

public class PhoneDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }

    [CanBeNull]
    public string RegexPattern { get; set; }
}