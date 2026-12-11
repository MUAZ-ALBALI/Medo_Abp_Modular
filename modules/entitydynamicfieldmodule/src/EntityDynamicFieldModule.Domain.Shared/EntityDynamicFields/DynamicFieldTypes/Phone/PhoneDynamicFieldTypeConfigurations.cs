using JetBrains.Annotations;
using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Phone;

public class PhoneDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    [Range(3, 20)]
    public int MinLength { get; set; }
    [Range(3, 20)]
    public int MaxLength { get; set; }

    [CanBeNull]
    public string RegexPattern { get; set; }
}