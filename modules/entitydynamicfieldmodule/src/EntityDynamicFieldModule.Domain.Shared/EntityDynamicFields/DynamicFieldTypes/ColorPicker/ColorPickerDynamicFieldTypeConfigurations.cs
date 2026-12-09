using JetBrains.Annotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.ColorPicker;

public class ColorPickerDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    [CanBeNull]
    public string RegexPattern { get; set; }
}