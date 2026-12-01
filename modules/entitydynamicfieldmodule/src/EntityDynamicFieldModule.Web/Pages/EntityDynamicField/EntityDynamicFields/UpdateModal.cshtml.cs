using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Localization;

namespace EntityDynamicFieldModule.Web.Pages.EntityDynamicField.EntityDynamicFields;

public class UpdateModalModel : EntityDynamicFieldModulePageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public string EntityName { get; set; }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public string DynamicFieldType { get; set; }
    public string DynamicFieldType_LocalizationItemKey { get; set; }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public DynamicFieldCreateUpdateDto DynamicFieldViewModel { get; set; }

    private readonly ILanguageProvider _languageProvider;
    private readonly IEntityDynamicFieldAppService _entityDynamicFieldAppService;

    public UpdateModalModel(IEntityDynamicFieldAppService entityDynamicFieldAppService,
        ILanguageProvider languageProvider)
    {
        _entityDynamicFieldAppService = entityDynamicFieldAppService;
        _languageProvider = languageProvider;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id == Guid.Empty)
        {
            DynamicFieldViewModel = new()
            {
                EntityName = EntityName,
                DynamicFieldType = DynamicFieldType,
                Configurations = JToken.Parse(await _entityDynamicFieldAppService.GetConfigurationJsonTemplateAsync(DynamicFieldType)).ToString(Formatting.Indented)
            };

            #region Translations

            var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
            languages.ForEach(language =>
            {
                DynamicFieldViewModel.Translations.Add(new()
                {
                    Language = language.CultureName
                });
            });

            #endregion
        }
        else
        {
            DynamicFieldViewModel = await _entityDynamicFieldAppService.GetForEditAsync(Id);
            DynamicFieldType = DynamicFieldViewModel.DynamicFieldType;
        }

        DynamicFieldType_LocalizationItemKey = (await _entityDynamicFieldAppService.GetDynamicFieldTypesAsync()).FirstOrDefault(x => x.Name == DynamicFieldType).LocalizationKey;

        return Page();
    }

    public async Task<NoContentResult> OnPostAsync()
    {
        ValidateModel();

        await _entityDynamicFieldAppService.UpdateAsync(DynamicFieldViewModel);

        return NoContent();
    }
}
