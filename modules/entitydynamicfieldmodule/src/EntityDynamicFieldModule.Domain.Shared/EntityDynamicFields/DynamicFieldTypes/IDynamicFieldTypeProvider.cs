using JetBrains.Annotations;
using System.Threading.Tasks;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;

public interface IDynamicFieldTypeProvider
{
    TConfigurations GetConfigurations<TConfigurations>(IEntityDynamicFieldMetadata metadata);

    Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata);

    Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues);

    [ItemCanBeNull]
    Task<object> CreateConfigurationsObjectOrNullAsync();
}