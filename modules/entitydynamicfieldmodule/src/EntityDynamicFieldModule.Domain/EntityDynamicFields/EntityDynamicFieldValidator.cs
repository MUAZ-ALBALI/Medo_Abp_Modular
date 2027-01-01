using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldValidator : IEntityDynamicFieldValidator, ITransientDependency
{
    private readonly IDynamicFieldTypeProviderResolver _dynamicFieldTypeProviderResolver;
    private readonly IEntityDynamicFieldRepository _entityDynamicFieldRepository;
    public EntityDynamicFieldValidator(IDynamicFieldTypeProviderResolver dynamicFieldTypeProviderResolver,
        IEntityDynamicFieldRepository entityDynamicFieldRepository)
    {
        _dynamicFieldTypeProviderResolver = dynamicFieldTypeProviderResolver;
        _entityDynamicFieldRepository = entityDynamicFieldRepository;
    }

    public virtual async Task ValidateTemplatesAsync(string entityName)
    {
        await ValidateTemplatesAsync(await _entityDynamicFieldRepository.GetCachedListAsync(entityName));
    }

    public virtual async Task ValidateTemplatesAsync(IEnumerable<IEntityDynamicFieldMetadata> metadataList)
    {
        // Walk the whole tree: a Repeater can contain other fields, including Repeaters.
        var visited = new HashSet<System.Guid>();
        var stack = new Stack<(IEntityDynamicFieldMetadata Template, int Level)>(metadataList.Reverse().Select(x => (x, 1)));

        while (stack.Count > 0)
        {
            var (template, level) = stack.Pop();
            if (!visited.Add(template.Id))
                continue;

            if (level > EntityDynamicFieldConsts.MaxNestingLevel)
            {
                throw new BusinessException(EntityDynamicFieldModuleErrorCodes.RepeaterMaxNestingLevelExceeded)
                    .WithData("item", template.Name)
                    .WithData("max", EntityDynamicFieldConsts.MaxNestingLevel);
            }

            var provider = _dynamicFieldTypeProviderResolver.Resolve(template.DynamicFieldType);

            await provider.ValidateTemplateAsync(template);

            if (template is EntityDynamicField field && field.Children != null)
            {
                foreach (var child in field.Children.Where(x => !x.IsDeleted).OrderByDescending(x => x.Order))
                    stack.Push((child, level + 1));
            }
        }
    }

    public virtual async Task ValidateValuesAsync(IHasDynamicFields dynamicFields)
    {
        var metadataList = await _entityDynamicFieldRepository.GetCachedListAsync(dynamicFields.EntityDynamicField_EntityName);
        await ValidateValuesAsync(metadataList, dynamicFields);
    }

    public virtual async Task ValidateValuesAsync(IEnumerable<IEntityDynamicFieldMetadata> metadataList, IHasDynamicFields dynamicFields)
    {
        // No values posted at all: treat it as an empty form, so the missing (or required) fields are reported instead of a null reference.
        dynamicFields.DynamicFieldValues ??= [];

        if (dynamicFields.DynamicFieldValues.Select(x => x.Key)
            .Any(x => !metadataList.Select(m => m.Code).Contains(x)))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.UnexpectedItem)
                .WithData("item", dynamicFields.DynamicFieldValues.Select(x => x.Key)
                                    .Where(x => !metadataList.Select(m => m.Code).Contains(x))
                                    .JoinAsString(", "));
        }

        if (metadataList.Where(x => x.IsRequired).Select(m => m.Code)
            .Any(x => !dynamicFields.DynamicFieldValues.Select(d => d.Key).Contains(x)))
        {
            throw new BusinessException(EntityDynamicFieldModuleErrorCodes.MissingDynamicFieldType)
                .WithData("item", metadataList
                                    .Where(m => !dynamicFields.DynamicFieldValues.Select(x => x.Key).Contains(m.Code))
                                    .Select(m => m.Name)
                                    .JoinAsString(", "));
        }

        foreach (var metadata in metadataList)
        {
            var provider = _dynamicFieldTypeProviderResolver.Resolve(metadata.DynamicFieldType);

            await provider.ValidateValueAsync(metadata, dynamicFields);
        }
    }
}