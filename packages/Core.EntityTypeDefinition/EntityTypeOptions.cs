using JetBrains.Annotations;
using Volo.Abp;

namespace Core.EntityTypeDefinition;

public abstract class EntityTypeOptions
{
    public abstract EntityTypeDefinition GetDefinition(string definitionName);
}

public abstract class EntityTypeOptions<TEntityTypeDefinition> : EntityTypeOptions where TEntityTypeDefinition : EntityTypeDefinition
{
    protected Dictionary<string, TEntityTypeDefinition> EntityTypeDefinitions { get; } = [];

    public bool IsDefinedAsync([NotNull] string definitionName)
    {
        return EntityTypeDefinitions.ContainsKey(definitionName);
    }

    public override TEntityTypeDefinition GetDefinition([NotNull] string definitionName)
    {
        return EntityTypeDefinitions[definitionName];
    }

    public List<TEntityTypeDefinition> GetDefinitions()
    {
        return [.. EntityTypeDefinitions.Values.OrderBy(x => x.Order)];
    }

    public void AddOrUpdateDefinition([NotNull] TEntityTypeDefinition definition)
    {
        Check.NotNull(definition, nameof(definition));

        EntityTypeDefinitions[definition.Name] = definition;
    }

    public void RemoveDefinition([NotNull] string definitionName)
    {
        EntityTypeDefinitions.Remove(definitionName);
    }
}
