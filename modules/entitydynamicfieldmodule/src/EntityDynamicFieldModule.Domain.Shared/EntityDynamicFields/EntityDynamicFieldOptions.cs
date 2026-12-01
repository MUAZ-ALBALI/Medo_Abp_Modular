using Core.EntityTypeDefinition;
using JetBrains.Annotations;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldOptions : EntityTypeOptions<EntityDynamicFieldDefinition>
{
}

public class EntityDynamicFieldDefinition : EntityTypeDefinition
{
    public EntityDynamicFieldDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        bool allowMultiTenancy,
        int order) : base(name, localizationKey, order)
    {
        AllowMultiTenancy = allowMultiTenancy;
    }

    public bool AllowMultiTenancy { get; set; }
}
