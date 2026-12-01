namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;

public interface IDynamicFieldTypeProviderResolver
{
    IDynamicFieldTypeProvider Resolve(string providerName);
}