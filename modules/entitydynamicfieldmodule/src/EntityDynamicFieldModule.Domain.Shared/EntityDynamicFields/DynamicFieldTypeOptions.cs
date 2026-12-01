using Core.EntityTypeDefinition;
using JetBrains.Annotations;
using System;
using Volo.Abp;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class DynamicFieldTypeOptions : EntityTypeOptions<DynamicFieldTypeDefinition>
{
}

public class DynamicFieldTypeDefinition : EntityTypeDefinition
{
    public DynamicFieldTypeDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        int order,
        [NotNull] Type providerType) : base(name, localizationKey, order)
    {
        ProviderType = Check.NotNull(providerType, nameof(providerType));
    }

    public Type ProviderType { get; }
}
