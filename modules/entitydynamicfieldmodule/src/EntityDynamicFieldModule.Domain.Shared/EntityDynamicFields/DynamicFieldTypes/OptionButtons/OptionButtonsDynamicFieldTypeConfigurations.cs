using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.OptionButtons;

public class OptionButtonsDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public OptionButtonType OptionButtonType { get; set; }

    [Range(0, 100)]
    public int MinSelection { get; set; }
    [Range(1, 100)]
    public int MaxSelection { get; set; }
}