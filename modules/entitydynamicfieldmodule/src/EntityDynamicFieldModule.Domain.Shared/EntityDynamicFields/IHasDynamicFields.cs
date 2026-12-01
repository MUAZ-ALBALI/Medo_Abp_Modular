namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IHasDynamicFields
{
    public string EntityDynamicField_EntityName { get; }
    public string EntityDynamicField_EntityLocalizationKey { get; }

    DynamicFieldValue DynamicFieldValues { get; set; }
}
