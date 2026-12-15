using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;

public class RepeaterDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    [Range(1, 100)]
    public int Count { get; set; }
}