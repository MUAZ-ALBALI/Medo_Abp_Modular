using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;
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

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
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

        RemoveDeletedOptions(result);

        return new PagedResultDto<EntityDynamicFieldDto>
        {
            TotalCount = result.Count,
            Items = result
        };
    }

    private static void RemoveDeletedOptions(IEnumerable<EntityDynamicFieldDto> fields, int level = 1)
    {
        if (level > EntityDynamicFieldConsts.MaxNestingLevel + 1)
            return;

        foreach (var item in fields)
        {
            item.DynamicFieldOptions.RemoveAll(x => x.IsDeleted == true);
            RemoveDeletedOptions(item.Children ?? [], level + 1);
        }
    }

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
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

    /// <summary>
    /// Deletes the field and every field below it (a Repeater's children, their children, and so on).
    /// </summary>
    [Authorize(EntityDynamicFieldModulePermissions.Delete)]
    public virtual async Task DeleteAsync(Guid id)
    {
        var field = await _entityDynamicFieldRepository.GetAsync(id);
        var allFields = await _entityDynamicFieldRepository.GetListAsync(x => x.EntityName == field.EntityName);
        var byParent = allFields.Where(x => x.ParentId.HasValue).ToLookup(x => x.ParentId.Value);

        var ids = new List<Guid>();
        var visited = new HashSet<Guid>();
        var stack = new Stack<Guid>();
        stack.Push(id);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (!visited.Add(current))
                continue;

            ids.Add(current);
            foreach (var child in byParent[current])
                stack.Push(child.Id);
        }

        // Children first, so no field is left pointing to a deleted parent if the delete stops half way.
        ids.Reverse();
        await _entityDynamicFieldRepository.DeleteManyAsync(ids);
    }

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
    public virtual async Task<EntityDynamicFieldDto> UpdateAsync(DynamicFieldCreateUpdateDto input)
    {
        var listEnabledSettings = await _entityDynamicFieldsSettingsAppService.GetEnabledsAsync();
        var EntityNameSettings = listEnabledSettings.FirstOrDefault(x => x.EntityName == input.EntityName) ?? throw new UserFriendlyException(L["{0} Dynamic Field Not Enabled", input.EntityName]);

        var dynamicField = await _entityDynamicFieldRepository.FindAsync(x => x.EntityName == input.EntityName && x.Id == input.Id);

        var list = await _entityDynamicFieldRepository.GetCachedListAsync(input.EntityName);
        var tree = EntityDynamicFieldTree.Flatten(list).ToList();

        // The parent can't be changed after creation, so use the stored one when updating.
        var parentId = dynamicField != null ? dynamicField.ParentId : input.ParentId;
        input.ParentId = parentId;

        // Fields at the same level are the keys of one value object (the entity values, or one Repeater section),
        // so the code only has to be unique among its siblings.
        List<EntityDynamicField> siblings;
        if (parentId.HasValue)
        {
            var parent = tree.FirstOrDefault(x => x.Field.Id == parentId.Value);
            if (parent.Field == null || parent.Field.DynamicFieldType != RepeaterDynamicFieldTypeProviderKey.Name || parentId.Value == input.Id)
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidParent)
                    .WithData("item", input.Name);
            }

            // Recursion guard: the new field sits one level below its parent.
            if (parent.Level + 1 > EntityDynamicFieldConsts.MaxNestingLevel)
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.RepeaterMaxNestingLevelExceeded)
                    .WithData("item", input.Name)
                    .WithData("max", EntityDynamicFieldConsts.MaxNestingLevel);
            }

            siblings = [.. parent.Field.Children ?? []];
        }
        else
        {
            siblings = list;
        }

        if (siblings.Any(x => x.Id != input.Id && x.Code == input.Code))
            throw new UserFriendlyException(L["Code Already Exists"]);

        // The limit counts the top level fields of the entity.
        if (input.Id == Guid.Empty && !parentId.HasValue)
            if (EntityNameSettings.AllowedFieldsCount <= list.Count)
                throw new UserFriendlyException(L["{0} AllowedFieldsCount is {1}", input.EntityName, EntityNameSettings.AllowedFieldsCount]);

        // Validate Configuration Json
        var provider = _entityDynamicFieldTypeProviderResolver.Resolve(input.DynamicFieldType);
        await provider.ValidateTemplateAsync(input);

        if (input.Id == Guid.Empty)
        {
            input.Id = GuidGenerator.Create();
            input.Order = siblings.Count > 0 ? (siblings.Max(x => x.Order) + 1) : 1;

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

    [Authorize(EntityDynamicFieldModulePermissions.Update)]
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
