namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.NumberBox;

public class NumberBoxDynamicFieldTypeConfigurations : IDynamicFieldTypeConfigurations
{
    public byte DecimalPlaces { get; set; }

    public long? MinValue { get; set; }
    public long? MaxValue { get; set; }

    //TODO: configur following in Html
    //public NumberUi NumberUi { get; set; }
}