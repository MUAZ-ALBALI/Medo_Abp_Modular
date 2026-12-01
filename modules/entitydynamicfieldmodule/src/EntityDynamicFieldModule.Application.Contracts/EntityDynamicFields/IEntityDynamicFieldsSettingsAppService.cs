using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public interface IEntityDynamicFieldsSettingsAppService : IApplicationService
{
    Task<List<EntityDynamicFieldSettingsDto>> GetAsync();

    Task UpdateAsync(List<EntityDynamicFieldSettingsDto> input);

    Task<List<EntityDynamicFieldSettingsDto>> GetEnabledsAsync();
}
