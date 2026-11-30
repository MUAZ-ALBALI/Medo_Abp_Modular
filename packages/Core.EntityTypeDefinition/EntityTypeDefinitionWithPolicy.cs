using JetBrains.Annotations;

namespace Core.EntityTypeDefinition;

public class EntityTypeDefinitionWithPolicy : EntityTypeDefinition
{
    public const string Anonymous = "Anonymous";
    public const string Authorize = "Authorize";

    public EntityTypeDefinitionWithPolicy(
        [NotNull] string entityType,
        [CanBeNull] string localizationKey,
        int order,
        IEnumerable<string> getPolicies = null,
        IEnumerable<string> createPolicies = null,
        IEnumerable<string> updatePolicies = null,
        IEnumerable<string> deletePolicies = null) : base(entityType, localizationKey, order)
    {
        if (getPolicies != null)
            GetPolicies = [.. GetPolicies, .. getPolicies];

        if (createPolicies != null)
            CreatePolicies = [.. CreatePolicies, .. createPolicies];

        if (updatePolicies != null)
            UpdatePolicies = [.. UpdatePolicies, .. updatePolicies];

        if (deletePolicies != null)
            DeletePolicies = [.. DeletePolicies, .. deletePolicies];
    }

    [NotNull]
    public virtual ICollection<string> GetPolicies { get; } = [];

    [NotNull]
    public virtual ICollection<string> CreatePolicies { get; } = [];

    [NotNull]
    public virtual ICollection<string> UpdatePolicies { get; } = [];

    [NotNull]
    public virtual ICollection<string> DeletePolicies { get; } = [];
}
