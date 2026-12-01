using JetBrains.Annotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.ColorPicker;

public class ColorPickerDynamicFieldTypeConfigurations
{
    [CanBeNull]
    public string RegexPattern { get; set; }
}