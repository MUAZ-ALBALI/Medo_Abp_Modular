using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;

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

    public override Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        //var configurations = GetConfigurations<RepeaterDynamicFieldTypeConfigurations>(metadata);

        //if (configurations.Count)
        //{
        //    throw new BusinessException(EntityDynamicFieldModuleErrorCodes.RepeaterInvalidCount)
        //        .WithData("item", metadata.Name);
        //}

        return Task.CompletedTask;
    }

    public override async Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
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

        if (metadata.IsRequired && sections.Count == 0)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        var children = await _entityDynamicFieldRepository.GetListAsync(x => x.ParentId == metadata.Id);

        var providerResolver = LazyServiceProvider.LazyGetRequiredService<IDynamicFieldTypeProviderResolver>();

        foreach (var child in children)
        {
            var provider = providerResolver.Resolve(child.DynamicFieldType);

            foreach (var section in sections)
            {
                section.TryAdd(child.Code, null);
                await provider.ValidateValueAsync(child, new RepeaterSectionDynamicFields(dynamicFieldValues, section));
            }
        }

        dynamicFieldValues.DynamicFieldValues[metadata.Code] = sections;
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new RepeaterDynamicFieldTypeConfigurations());
    }

    private sealed class RepeaterSectionDynamicFields : IHasDynamicFields
    {
        private readonly IHasDynamicFields _parent;

        public RepeaterSectionDynamicFields(IHasDynamicFields parent, DynamicFieldValue dynamicFieldValues)
        {
            _parent = parent;
            DynamicFieldValues = dynamicFieldValues;
        }

        public string EntityDynamicField_EntityName => _parent.EntityDynamicField_EntityName;

        public string EntityDynamicField_EntityLocalizationKey => _parent.EntityDynamicField_EntityLocalizationKey;

        public DynamicFieldValue DynamicFieldValues { get; set; }
    }
}
