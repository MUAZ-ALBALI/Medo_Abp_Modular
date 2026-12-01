namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Textarea;

public class TextareaDynamicFieldTypeConfigurations
{
    public int Rows { get; set; } = 3;

    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }

    public bool IsEditor { get; set; }
}