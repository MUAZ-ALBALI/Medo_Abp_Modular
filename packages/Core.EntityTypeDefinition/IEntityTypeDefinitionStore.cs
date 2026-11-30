using JetBrains.Annotations;
using Volo.Abp.DependencyInjection;

namespace Core.EntityTypeDefinition;

public interface IEntityTypeDefinitionStore<TEntityTypeOptions> : ITransientDependency
    where TEntityTypeOptions : EntityTypeOptions
{
    TEntityTypeOptions Options { get; }

    Task<bool> CheckGetPoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false);
    Task<bool> CheckCreatePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false);
    Task<bool> CheckUpdatePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false);
    Task<bool> CheckDeletePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false);
}
