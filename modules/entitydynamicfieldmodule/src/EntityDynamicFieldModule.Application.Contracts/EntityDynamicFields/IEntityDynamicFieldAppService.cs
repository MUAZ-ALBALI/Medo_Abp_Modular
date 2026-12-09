using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IEntityDynamicFieldAppService : IApplicationService
{
    Task<List<DynamicFieldTypeDefinition>> GetDynamicFieldTypesAsync();
    Task<Type> GetConfigurationTypeAsync(string dynamicFieldTypeDefinitionName);
    Task<string> GetConfigurationJsonTemplateAsync(string dynamicFieldTypeDefinitionName);

    Task<PagedResultDto<EntityDynamicFieldDto>> GetListAsync(GetDynamicFieldsFilterListDto input);
    Task<DynamicFieldCreateUpdateDto> GetForEditAsync(Guid id);
    Task DeleteAsync(Guid id);
    Task<EntityDynamicFieldDto> UpdateAsync(DynamicFieldCreateUpdateDto input);

    Task<DynamicFieldOptionCreateUpdateDto> GetOptionForEditAsync(Guid fieldId, Guid id);
    Task DeleteOptionAsync(Guid fieldId, Guid id);
    Task<DynamicFieldOptionDto> UpdateOptionAsync(Guid fieldId, DynamicFieldOptionCreateUpdateDto input);
}
