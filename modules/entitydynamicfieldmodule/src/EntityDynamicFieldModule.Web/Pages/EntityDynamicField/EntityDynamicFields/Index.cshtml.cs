using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NUglify.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;

namespace EntityDynamicFieldModule.Web.Pages.EntityDynamicField.EntityDynamicFields;

public class IndexModel : EntityDynamicFieldModulePageModel
{
    [BindProperty]
    public GetDynamicFieldsFilterListDto DynamicFieldsFilterList { get; set; } = new();

    public IEnumerable<SelectListItem> EntityNames { get; set; }
    public IEnumerable<SelectListItem> DynamicFieldTypes { get; set; }

    private readonly IEntityDynamicFieldsSettingsAppService _entityDynamicFieldsSettingsAppService;
    private readonly IEntityDynamicFieldAppService _entityDynamicFieldAppService;

    public IndexModel(IEntityDynamicFieldsSettingsAppService entityDynamicFieldsSettingsAppService,
        IEntityDynamicFieldAppService entityDynamicFieldAppService)
    {
        _entityDynamicFieldsSettingsAppService = entityDynamicFieldsSettingsAppService;
        _entityDynamicFieldAppService = entityDynamicFieldAppService;
    }

    public async Task OnGetAsync()
    {
        var listEnabledSettings = await _entityDynamicFieldsSettingsAppService.GetEnabledsAsync();

        EntityNames = listEnabledSettings.Select(x => new SelectListItem(L[x.EntityLocalizationKey].Value, x.EntityName));
        DynamicFieldsFilterList.EntityName ??= EntityNames?.FirstOrDefault()?.Value;
        DynamicFieldTypes = (await _entityDynamicFieldAppService.GetDynamicFieldTypesAsync()).Select(x => new SelectListItem(L[x.LocalizationKey].Value, x.Name));
        var EntityNameSettings = listEnabledSettings.FirstOrDefault(x => x.EntityName == DynamicFieldsFilterList.EntityName);
        if (!DynamicFieldsFilterList.EntityName.IsNullOrWhiteSpace() && EntityNameSettings == null)
            throw new UserFriendlyException(L["{0} Dynamic Field Not Enabled", DynamicFieldsFilterList.EntityName]);

        await Task.CompletedTask;
    }
}
