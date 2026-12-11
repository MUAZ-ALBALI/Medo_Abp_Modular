using JetBrains.Annotations;
using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TextBox;

public class TextBoxDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    [Range(0, 100)]
    public int MinLength { get; set; }
    [Range(1, 1024)]
    public int MaxLength { get; set; }

    [CanBeNull]
    public string RegexPattern { get; set; }
}