using Core.EntityTypeDefinition;
using JetBrains.Annotations;
using Volo.Abp.MultiTenancy;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldOptions : EntityTypeOptions<EntityDynamicFieldDefinition>
{
}

public class EntityDynamicFieldDefinition : EntityTypeDefinition
{
    public EntityDynamicFieldDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        MultiTenancySides multiTenancySides,
        int order) : base(name, localizationKey, order)
    {
        MultiTenancySides = multiTenancySides;
    }

    public MultiTenancySides MultiTenancySides { get; set; }
}
