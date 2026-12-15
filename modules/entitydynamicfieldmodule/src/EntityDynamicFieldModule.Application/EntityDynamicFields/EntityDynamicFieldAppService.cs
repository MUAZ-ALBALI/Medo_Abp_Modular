using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;
using EntityDynamicFieldModule.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Json;
using Volo.Abp.Localization;

namespace EntityDynamicFieldModule.EntityDynamicFields;

[Authorize(EntityDynamicFieldModulePermissions.Default)]
public class EntityDynamicFieldAppService : EntityDynamicFieldModuleAppService, IEntityDynamicFieldAppService
{
    private readonly IEntityDynamicFieldRepository _entityDynamicFieldRepository;
    private readonly IEntityDynamicFieldsSettingsAppService _entityDynamicFieldsSettingsAppService;
    private readonly ILanguageProvider _languageProvider;
    private readonly IJsonSerializer _jsonSerializer;
    private readonly IDynamicFieldTypeProviderResolver _entityDynamicFieldTypeProviderResolver;
    private readonly DynamicFieldTypeOptions _entityDynamicFieldTypeOptions;

    public EntityDynamicFieldAppService(
        IEntityDynamicFieldRepository entityDynamicFieldRepository,
        IEntityDynamicFieldsSettingsAppService entityDynamicFieldsSettingsAppService,
        ILanguageProvider languageProvider,
        IJsonSerializer jsonSerializer,
        IDynamicFieldTypeProviderResolver entityDynamicFieldTypeProviderResolver,
        IOptions<DynamicFieldTypeOptions> entityDynamicFieldTypeOptions)
    {
        _entityDynamicFieldRepository = entityDynamicFieldRepository;
        _entityDynamicFieldsSettingsAppService = entityDynamicFieldsSettingsAppService;
        _languageProvider = languageProvider;
        _jsonSerializer = jsonSerializer;
        _entityDynamicFieldTypeProviderResolver = entityDynamicFieldTypeProviderResolver;
        _entityDynamicFieldTypeOptions = entityDynamicFieldTypeOptions.Value;
    }

    public async Task<List<DynamicFieldTypeDefinition>> GetDynamicFieldTypesAsync()
    {
        return _entityDynamicFieldTypeOptions.GetDefinitions();
    }

    public async Task<Type> GetConfigurationTypeAsync(string dynamicFieldTypeDefinitionName)
    {
        var provider = _entityDynamicFieldTypeProviderResolver.Resolve(dynamicFieldTypeDefinitionName);
        var configurations = await provider.CreateConfigurationsObjectOrNullAsync();

        return configurations?.GetType();
    }

    public async Task<string> GetConfigurationJsonTemplateAsync(string dynamicFieldTypeDefinitionName)
    {
        var provider = _entityDynamicFieldTypeProviderResolver.Resolve(dynamicFieldTypeDefinitionName);
        var configurations = await provider.CreateConfigurationsObjectOrNullAsync();

        return configurations is null ? null : _jsonSerializer.Serialize(configurations);
    }

    /// <summary>
    /// Merge Missing Properties 
    /// ex: if db contains old configuration and the the Configuration Json Template added a new items
    /// </summary>
    private static JToken MergeMissingProperties(JToken template, JToken existing)
    {
        if (template is not JObject templateObject ||
            existing is not JObject existingObject)
        {
            return existing;
        }

        foreach (var templateProperty in templateObject.Properties())
        {
            var propertyName = templateProperty.Name;

            // Property doesn't exist -> add the template's default value
            if (!existingObject.TryGetValue(propertyName, out var existingProperty))
            {
                existingObject[propertyName] = templateProperty.Value.DeepClone();
                continue;
            }

            // If both are objects, recursively merge them
            if (templateProperty.Value is JObject templateChild &&
                existingProperty is JObject existingChild)
            {
                MergeMissingProperties(templateChild, existingChild);
                continue;
            }

            // If the existing value is an empty array but the template
            // contains the expected default value, use the template value.
            if (existingProperty is JArray existingArray &&
                existingArray.Count == 0)
            {
                existingObject[propertyName] = templateProperty.Value.DeepClone();
            }
        }

        return existing;
    }

    public async Task<bool> PostReOrderTableAsync(ReOrderDynamicFieldDto input)
    {
        if (input.EntityName.IsNullOrWhiteSpace())
            throw new ArgumentNullException(nameof(input.EntityName));

        if (input.ListOrder.Count > 0)
        {
            var ids = input.ListOrder.Select(o => o.Id);
            var entities = await _entityDynamicFieldRepository.GetListAsync(x => x.EntityName == input.EntityName && ids.Contains(x.Id));

            foreach (var item in entities)
                item.Order = input.ListOrder.FirstOrDefault(x => x.Id == item.Id).Order;

            await _entityDynamicFieldRepository.UpdateManyAsync(entities);
        }

        return true;
    }

    [AllowAnonymous]
    public virtual async Task<PagedResultDto<EntityDynamicFieldDto>> GetListAsync(GetDynamicFieldsFilterListDto input)
    {
        var list = await _entityDynamicFieldRepository.GetCachedListAsync(input.EntityName, input.Filter);

        var result = ObjectMapper.Map<List<EntityDynamicField>, List<EntityDynamicFieldDto>>(list);

        foreach (var item in result)
            item.DynamicFieldOptions.RemoveAll(x => x.IsDeleted == true);

        return new PagedResultDto<EntityDynamicFieldDto>
        {
            TotalCount = result.Count,
            Items = result
        };
    }

    public async Task<DynamicFieldCreateUpdateDto> GetForEditAsync(Guid id)
    {
        var result = ObjectMapper.Map<EntityDynamicField, DynamicFieldCreateUpdateDto>(await _entityDynamicFieldRepository.GetAsync(id));

        result.Configurations =
            MergeMissingProperties(JToken.Parse(await GetConfigurationJsonTemplateAsync(result.DynamicFieldType)), JToken.Parse(result.Configurations))
            .ToString(Formatting.Indented);

        var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
        languages.ForEach(language =>
        {
            if (!result.Translations.Any(x => x.Language == language.CultureName))
                result.Translations.Add(new() { Language = language.CultureName });
        });

        return result;
    }

    [Authorize(EntityDynamicFieldModulePermissions.Delete)]
    public virtual async Task DeleteAsync(Guid id)
    {
        await _entityDynamicFieldRepository.DeleteAsync(id);
    }

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
    public virtual async Task<EntityDynamicFieldDto> UpdateAsync(DynamicFieldCreateUpdateDto input)
    {
        var listEnabledSettings = await _entityDynamicFieldsSettingsAppService.GetEnabledsAsync();
        var EntityNameSettings = listEnabledSettings.FirstOrDefault(x => x.EntityName == input.EntityName) ?? throw new UserFriendlyException(L["{0} Dynamic Field Not Enabled", input.EntityName]);

        var dynamicField = await _entityDynamicFieldRepository.FindAsync(x => x.EntityName == input.EntityName && x.Id == input.Id);

        var list = await _entityDynamicFieldRepository.GetCachedListAsync(input.EntityName);
        if (list.Any(x => x.Id != input.Id && x.Code == input.Code))
            throw new UserFriendlyException(L["Code Already Exists"]);

        if (input.Id == Guid.Empty)
            if (EntityNameSettings.AllowedFieldsCount <= list.Count)
                throw new UserFriendlyException(L["{0} AllowedFieldsCount is {1}", input.EntityName, EntityNameSettings.AllowedFieldsCount]);

        // Validate Configuration Json
        var provider = _entityDynamicFieldTypeProviderResolver.Resolve(input.DynamicFieldType);
        await provider.ValidateTemplateAsync(input);

        if (input.Id == Guid.Empty)
        {
            input.Id = GuidGenerator.Create();
            input.Order = list.Count > 0 ? (list.Max(x => x.Order) + 1) : 1;

            dynamicField = ObjectMapper.Map<DynamicFieldCreateUpdateDto, EntityDynamicField>(input);

            return ObjectMapper.Map<EntityDynamicField, EntityDynamicFieldDto>(
                await _entityDynamicFieldRepository.InsertAsync(dynamicField));
        }
        else
        {
            //do not update dynamicField.Code
            dynamicField.Name = input.Name;
            dynamicField.InfoText = input.InfoText;
            dynamicField.ColumnSize = input.ColumnSize;
            dynamicField.IsRequired = input.IsRequired;
            dynamicField.Configurations = input.Configurations;
            dynamicField.Order = input.Order;
            //dynamicField.ParentId = input.ParentId;
            dynamicField.Translations = ObjectMapper.Map<List<DynamicFieldTranslationDto>, List<DynamicFieldTranslation>>(input.Translations);

            return ObjectMapper.Map<EntityDynamicField, EntityDynamicFieldDto>(
                await _entityDynamicFieldRepository.UpdateAsync(dynamicField));
        }
    }

    #region DynamicFieldOption

    public async Task<DynamicFieldOptionCreateUpdateDto> GetOptionForEditAsync(Guid fieldId, Guid id)
    {
        var entity = await _entityDynamicFieldRepository.GetAsync(fieldId);

        var result = ObjectMapper.Map<DynamicFieldOption, DynamicFieldOptionCreateUpdateDto>(entity.DynamicFieldOptions.FirstOrDefault(x => x.OptionId == id));

        var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
        languages.ForEach(language =>
        {
            if (!result.Translations.Any(x => x.Language == language.CultureName))
                result.Translations.Add(new() { Language = language.CultureName });
        });

        return result;
    }

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
    public virtual async Task DeleteOptionAsync(Guid fieldId, Guid id)
    {
        var entity = await _entityDynamicFieldRepository.GetAsync(fieldId);

        var dynamicFieldOption = entity.DynamicFieldOptions.FirstOrDefault(x => x.OptionId == id);
        dynamicFieldOption.IsDeleted = true;

        await _entityDynamicFieldRepository.UpdateAsync(entity);
    }

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
    public virtual async Task<DynamicFieldOptionDto> UpdateOptionAsync(Guid fieldId, DynamicFieldOptionCreateUpdateDto input)
    {
        var entity = await _entityDynamicFieldRepository.GetAsync(fieldId);

        var dynamicFieldOption = input.OptionId == Guid.Empty ? null : entity.DynamicFieldOptions.FirstOrDefault(x => x.OptionId == input.OptionId);

        if (dynamicFieldOption == null)
        {
            input.OptionId = GuidGenerator.Create();
            dynamicFieldOption = ObjectMapper.Map<DynamicFieldOptionCreateUpdateDto, DynamicFieldOption>(input);
            entity.DynamicFieldOptions.Add(dynamicFieldOption);
        }
        else
        {
            dynamicFieldOption.Option = input.Option;
            dynamicFieldOption.Translations = ObjectMapper.Map<List<DynamicFieldOptionTranslationDto>, List<DynamicFieldOptionTranslation>>(input.Translations);
        }

        await _entityDynamicFieldRepository.UpdateAsync(entity);

        return ObjectMapper.Map<DynamicFieldOption, DynamicFieldOptionDto>(dynamicFieldOption);
    }

    #endregion
}
