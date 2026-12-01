using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.OptionButtons;

public class OptionButtonsDynamicFieldTypeProvider : DynamicFieldTypeProviderBase, IScopedDependency
{
    private readonly IEntityDynamicFieldRepository _entityDynamicFieldRepository;
    public OptionButtonsDynamicFieldTypeProvider(IEntityDynamicFieldRepository entityDynamicFieldRepository)
    {
        _entityDynamicFieldRepository = entityDynamicFieldRepository;
    }

    public static DynamicFieldTypeOptions RegisterType(DynamicFieldTypeOptions coreOptions, int order)
    {
        coreOptions.AddOrUpdateDefinition(new DynamicFieldTypeDefinition(
            OptionButtonsDynamicFieldTypeProviderKey.Name,
            OptionButtonsDynamicFieldTypeProviderKey.LocalizationItemKey,
            order,
            typeof(OptionButtonsDynamicFieldTypeProvider)
        ));

        return coreOptions;
    }

    public override Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata)
    {
        var configurations = GetConfigurations<OptionButtonsDynamicFieldTypeConfigurations>(metadata);

        if (!Enum.IsDefined(configurations.OptionButtonType))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.OptionButtonInvalidType)
                .WithData("item", metadata.Name);
        }

        if (configurations.MinSelection.HasValue && configurations.MaxSelection.HasValue &&
            configurations.MinSelection > configurations.MaxSelection)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.OptionButtonsInvalidMaxSelection)
                .WithData("item", metadata.Name);
        }

        return Task.CompletedTask;
    }

    public override async Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues)
    {
        var value = dynamicFieldValues.DynamicFieldValues[metadata.Code]?.ToString();
        var isEmptyValue = value.IsNullOrWhiteSpace();

        if (metadata.IsRequired && isEmptyValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        if (isEmptyValue)
        {
            value = string.Empty;
        }

        var configurations = GetConfigurations<OptionButtonsDynamicFieldTypeConfigurations>(metadata);

        var selections = configurations.OptionButtonType == OptionButtonType.MultiSelect
            ? value.Split(OptionButtonsDynamicFieldTypeProviderKey.SelectionSeparator, StringSplitOptions.RemoveEmptyEntries)
            : isEmptyValue ? [] : [value];

        var availableValues = (await _entityDynamicFieldRepository.GetAsync(metadata.Id))?.DynamicFieldOptions?
            .Where(x => !x.IsDeleted)
            .Select(x => x.OptionId.ToString());


        if (availableValues.Any() && selections.Any(selection => !availableValues.Contains(selection)))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                .WithData("item", metadata.Name);
        }

        if (configurations.OptionButtonType == OptionButtonType.Radio ||
            configurations.OptionButtonType == OptionButtonType.Select)
        {
            if (selections.Length > 1)
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.InvalidDynamicFieldTypeValue)
                    .WithData("item", metadata.Name);
            }
        }
        else if (configurations.OptionButtonType == OptionButtonType.MultiSelect)
        {
            if ((configurations.MinSelection.HasValue && selections.Length < configurations.MinSelection) ||
                (configurations.MaxSelection.HasValue && selections.Length > configurations.MaxSelection))
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.OptionButtonsInvalidOptionQuantitySelected)
                    .WithData("item", metadata.Name)
                    .WithData("min", configurations.MinSelection ?? 0)
                    .WithData("max", configurations.MaxSelection.HasValue ? configurations.MaxSelection.Value : "∞");
            }
        }
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new OptionButtonsDynamicFieldTypeConfigurations());
    }
}