using JetBrains.Annotations;
using Volo.Abp;

namespace Core.EntityTypeDefinition;

public class EntityTypeDefinition
{
    public EntityTypeDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        int order)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name));
        LocalizationKey = localizationKey;
        Order = order;
    }

    [NotNull]
    public string Name { get; }

    [CanBeNull]
    public string LocalizationKey { get; }

    public int Order { get; }
}