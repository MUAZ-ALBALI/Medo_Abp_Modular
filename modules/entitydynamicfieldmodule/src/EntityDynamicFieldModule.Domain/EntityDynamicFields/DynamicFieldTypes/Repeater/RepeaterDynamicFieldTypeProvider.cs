using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;

/// <summary>
/// A Repeater holds a list of sections. Each section is a <see cref="DynamicFieldValue"/> keyed by the child field codes.
/// Children can be of any type, including Repeater, up to <see cref="EntityDynamicFieldConsts.MaxNestingLevel"/> levels.
/// </summary>
public class RepeaterDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    private readonly IEntityDynamicFieldRepository _entityDynamicFieldRepository;
    public RepeaterDynamicFieldTypeProvider(IEntityDynamicFieldRepository entityDynamicFieldRepository)
    {
        _entityDynamicFieldRepository = entityDynamicFieldRepository;
    }

    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            RepeaterDynamicFieldTypeProviderKey.Name,
            RepeaterDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(RepeaterDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override async Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        //var configurations = GetConfigurations<RepeaterDynamicFieldTypeConfigurations>(metadata);

        //if (configurations.Count)
        //{
        //    throw new BusinessException(EntityDynamicFieldModuleErrorCodes.RepeaterInvalidCount)
        //        .WithData("item", metadata.Name);
        //}

        return;
    }

    public override async Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
        // Recursion guard: a section of a Repeater is validated with a RepeaterSectionDynamicFields,
        // so a nested Repeater knows how deep it is.
        var level = dynamicFieldValues is RepeaterSectionDynamicFields parentSection ? parentSection.Level + 1 : 1;
        if (level > EntityDynamicFieldConsts.MaxNestingLevel)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.RepeaterMaxNestingLevelExceeded)
                .WithData("item", metadata.Name)
                .WithData("max", EntityDynamicFieldConsts.MaxNestingLevel);
        }

        List<DynamicFieldValue> sections;

        try
        {
            dynamicFieldValues.DynamicFieldValues.TryGetValue(metadata.Code, out var value);
            sections = DynamicFieldValue.DeserializeList(value);
        }
        catch (JsonException)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        // A section must be a JSON object: "[null]" would otherwise fail with a null reference below.
        if (sections.Any(x => x is null))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        if (metadata.IsRequired && sections.Count == 0)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        var children = await GetChildrenAsync(metadata, dynamicFieldValues.EntityDynamicField_EntityName);
        var childCodes = children.Select(x => x.Code).ToHashSet();

        var providerResolver = LazyServiceProvider.LazyGetRequiredService<IDynamicFieldTypeProviderResolver>();

        foreach (var section in sections)
        {
            var unexpected = section.Keys.Where(x => !childCodes.Contains(x) && x != RepeaterDynamicFieldTypeProviderKey.SectionIdKey).ToList();
            if (unexpected.Count > 0)
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.UnexpectedItem)
                    .WithData("item", unexpected.Select(x => $"{metadata.Name}.{x}").JoinAsString(", "));
            }

            var sectionFields = new RepeaterSectionDynamicFields(dynamicFieldValues, section, level);

            foreach (var child in children)
            {
                section.TryAdd(child.Code, null);

                var provider = providerResolver.Resolve(child.DynamicFieldType);
                await provider.ValidateValueAsync(child, sectionFields);
            }
        }

        dynamicFieldValues.DynamicFieldValues[metadata.Code] = sections;
    }

    public override async Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return new RepeaterDynamicFieldTypeConfigurations();
    }

    /// <summary>
    /// Uses the children already loaded with the cached tree when there are any, and falls back to the database otherwise.
    /// </summary>
    protected virtual async Task<List<EntityDynamicField>> GetChildrenAsync(IEntityDynamicFieldMetadata metadata, string entityName)
    {
        if (metadata is EntityDynamicField field && field.Children is { Count: > 0 })
        {
            return [.. field.Children.Where(x => !x.IsDeleted).OrderBy(x => x.Order)];
        }

        if (!string.IsNullOrWhiteSpace(entityName))
        {
            var cached = EntityDynamicFieldTree.Flatten(await _entityDynamicFieldRepository.GetCachedListAsync(entityName))
                .Select(x => x.Field)
                .FirstOrDefault(x => x.Id == metadata.Id);

            if (cached != null)
                return [.. (cached.Children ?? []).OrderBy(x => x.Order)];
        }

        return [.. (await _entityDynamicFieldRepository.GetListAsync(x => x.ParentId == metadata.Id)).OrderBy(x => x.Order)];
    }

    private sealed class RepeaterSectionDynamicFields : IHasDynamicFields
    {
        private readonly IHasDynamicFields _parent;

        public RepeaterSectionDynamicFields(IHasDynamicFields parent, DynamicFieldValue dynamicFieldValues, int level)
        {
            _parent = parent;
            DynamicFieldValues = dynamicFieldValues;
            Level = level;
        }

        /// <summary>
        /// Level of the Repeater that owns this section (1 for a root Repeater).
        /// </summary>
        public int Level { get; }

        public string EntityDynamicField_EntityName => _parent.EntityDynamicField_EntityName;

        public string EntityDynamicField_EntityLocalizationKey => _parent.EntityDynamicField_EntityLocalizationKey;

        public DynamicFieldValue DynamicFieldValues { get; set; }
    }
}
