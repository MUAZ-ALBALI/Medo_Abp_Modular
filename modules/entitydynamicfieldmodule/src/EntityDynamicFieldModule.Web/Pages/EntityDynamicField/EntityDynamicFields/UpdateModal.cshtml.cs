using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;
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
    public Guid? ParentId { get; set; }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public string DynamicFieldType { get; set; }
    public string DynamicFieldType_LocalizationItemKey { get; set; }

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public DynamicFieldCreateUpdateDto DynamicFieldViewModel { get; set; }

    public IDynamicFieldTypeConfigurations ConfigurationViewModel { get; set; }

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
                ParentId = ParentId,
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
            ParentId = DynamicFieldViewModel.ParentId;
        }

        var configurationType = await _entityDynamicFieldAppService.GetConfigurationTypeAsync(DynamicFieldType);
        if (configurationType != null)
        {
            var configuration = JsonConvert.DeserializeObject(DynamicFieldViewModel.Configurations, configurationType)
                ?? throw new JsonSerializationException("The dynamic field configuration must be a JSON object.");

            ConfigurationViewModel = configuration as IDynamicFieldTypeConfigurations
                ?? throw new JsonSerializationException($"Configuration type '{configurationType.Name}' must implement {nameof(IDynamicFieldTypeConfigurations)}.");
        }

        DynamicFieldType_LocalizationItemKey = (await _entityDynamicFieldAppService.GetDynamicFieldTypesAsync()).FirstOrDefault(x => x.Name == DynamicFieldType).LocalizationKey;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var configurationType = await _entityDynamicFieldAppService.GetConfigurationTypeAsync(DynamicFieldViewModel.DynamicFieldType);
        if (configurationType != null)
        {
            var configurations = JObject.Parse(DynamicFieldViewModel.Configurations);
            var form = await Request.ReadFormAsync();

            foreach (var property in configurationType.GetProperties())
            {
                if (!form.TryGetValue($"{nameof(ConfigurationViewModel)}.{property.Name}", out var values) || values.Count == 0)
                    continue;

                var existingProperty = configurations.Property(property.Name, StringComparison.OrdinalIgnoreCase);
                if (existingProperty == null)
                {
                    configurations.Add(property.Name, values.FirstOrDefault().ToString());
                }
                else
                {
                    existingProperty.Value = values.FirstOrDefault().ToString();
                }
            }

            DynamicFieldViewModel.Configurations = configurations.ToString(Formatting.None);
        }

        ValidateModel();

        return new JsonResult(new
        {
            IsNew = DynamicFieldViewModel.Id == Guid.Empty,
            Field = await _entityDynamicFieldAppService.UpdateAsync(DynamicFieldViewModel)
        });
    }
}
