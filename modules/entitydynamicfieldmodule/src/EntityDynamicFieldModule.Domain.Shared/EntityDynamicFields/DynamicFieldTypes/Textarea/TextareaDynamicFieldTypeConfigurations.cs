using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Textarea;

public class TextareaDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    [Range(1, 100)]
    public int Rows { get; set; } = 3;

    [Range(0, int.MaxValue)]
    public int MinLength { get; set; }
    [Range(1, int.MaxValue)]
    public int MaxLength { get; set; }

    public bool IsEditor { get; set; }
}