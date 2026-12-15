using System;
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
        var value = dynamicFieldValues.DynamicFieldValues[metadata.Code]?.ToString();
        var isEmptyValue = value.IsNullOrWhiteSpace();

        if (metadata.IsRequired && isEmptyValue)
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.DynamicFieldTypeValueIsRequired)
                .WithData("item", metadata.Name);
        }

        var children = await _entityDynamicFieldRepository.GetListAsync(x => x.ParentId == metadata.Id);

        var providerResolver = LazyServiceProvider.LazyGetRequiredService<IDynamicFieldTypeProviderResolver>();

        foreach (var child in children)
        {
            var provider = providerResolver.Resolve(child.DynamicFieldType);
            await provider.ValidateValueAsync(child, dynamicFieldValues);
        }
    }

    public override Task<object> CreateConfigurationsObjectOrNullAsync()
    {
        return Task.FromResult<object>(new RepeaterDynamicFieldTypeConfigurations());
    }
}
