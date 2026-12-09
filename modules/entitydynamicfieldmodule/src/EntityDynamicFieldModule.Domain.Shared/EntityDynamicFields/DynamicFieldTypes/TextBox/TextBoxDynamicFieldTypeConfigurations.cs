using JetBrains.Annotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TextBox;

public class TextBoxDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }

    [CanBeNull]
    public string RegexPattern { get; set; }
}