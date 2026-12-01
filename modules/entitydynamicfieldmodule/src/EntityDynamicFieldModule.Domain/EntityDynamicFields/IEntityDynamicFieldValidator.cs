using System.Collections.Generic;
using System.Threading.Tasks;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IEntityDynamicFieldValidator
{
    Task ValidateTemplatesAsync(string entityName);
    Task ValidateTemplatesAsync(IEnumerable<IEntityDynamicFieldMetadata> metadataList);

    Task ValidateValuesAsync(IHasDynamicFields dynamicFields);
    Task ValidateValuesAsync(IEnumerable<IEntityDynamicFieldMetadata> metadataList, IHasDynamicFields dynamicFields);
}