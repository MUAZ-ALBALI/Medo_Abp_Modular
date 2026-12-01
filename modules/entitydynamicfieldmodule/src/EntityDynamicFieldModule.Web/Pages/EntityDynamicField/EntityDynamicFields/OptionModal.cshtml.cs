using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Volo.Abp.Localization;

namespace EntityDynamicFieldModule.Web.Pages.EntityDynamicField.EntityDynamicFields;

public class OptionModalModel : EntityDynamicFieldModulePageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid FieldId { get; set; }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public DynamicFieldOptionCreateUpdateDto DynamicFieldOptionViewModel { get; set; }

    private readonly ILanguageProvider _languageProvider;
    private readonly IEntityDynamicFieldAppService _entityDynamicFieldAppService;
    public OptionModalModel(IEntityDynamicFieldAppService entityDynamicFieldAppService, ILanguageProvider languageProvider)
    {
        _entityDynamicFieldAppService = entityDynamicFieldAppService;
        _languageProvider = languageProvider;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id == Guid.Empty)
        {
            DynamicFieldOptionViewModel = new();

            #region Translations

            var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
            languages.ForEach(language =>
            {
                DynamicFieldOptionViewModel.Translations.Add(new()
                {
                    Language = language.CultureName
                });
            });

            #endregion
        }
        else
        {
            DynamicFieldOptionViewModel = await _entityDynamicFieldAppService.GetOptionForEditAsync(FieldId, Id);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateModel();

        var DynamicFieldOption = await _entityDynamicFieldAppService.UpdateOptionAsync(FieldId, DynamicFieldOptionViewModel);

        return new JsonResult(new
        {
            DynamicFieldOption,
            FieldId,
            IsNew = Id == Guid.Empty
        });
    }
}
