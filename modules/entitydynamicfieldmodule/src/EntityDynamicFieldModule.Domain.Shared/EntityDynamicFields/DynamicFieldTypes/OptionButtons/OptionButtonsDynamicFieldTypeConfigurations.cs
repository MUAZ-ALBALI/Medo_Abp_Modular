namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.OptionButtons;

public class OptionButtonsDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public OptionButtonType OptionButtonType { get; set; }

    public int? MinSelection { get; set; }
    public int? MaxSelection { get; set; }
}