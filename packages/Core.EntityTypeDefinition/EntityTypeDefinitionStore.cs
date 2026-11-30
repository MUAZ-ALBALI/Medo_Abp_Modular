using JetBrains.Annotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Volo.Abp.Authorization;
using Volo.Abp.Users;

namespace Core.EntityTypeDefinition;

public class EntityTypeDefinitionStore<TEntityTypeOptions> : IEntityTypeDefinitionStore<TEntityTypeOptions>
    where TEntityTypeOptions : EntityTypeOptions
{
    public TEntityTypeOptions Options { get; }

    protected ICurrentUser CurrentUser { get; }
    protected IAuthorizationService AuthorizationService { get; }

    public EntityTypeDefinitionStore(IOptions<TEntityTypeOptions> options,
        ICurrentUser currentUser,
        IAuthorizationService authorizationService)
    {
        Options = options.Value;
        CurrentUser = currentUser;
        AuthorizationService = authorizationService;
    }

    public virtual async Task<bool> CheckGetPoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false)
    {
        if (Options.GetDefinition(definitionName) is EntityTypeDefinitionWithPolicy policyOptions)
            return await CheckAnyOfPoliciesAsync(policyOptions.GetPolicies, ignoreUnauthorizedException);

        return false;
    }

    public virtual async Task<bool> CheckCreatePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false)
    {
        if (Options.GetDefinition(definitionName) is EntityTypeDefinitionWithPolicy policyOptions)
            return await CheckAnyOfPoliciesAsync(policyOptions.CreatePolicies, ignoreUnauthorizedException);

        return false;
    }

    public virtual async Task<bool> CheckUpdatePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false)
    {
        if (Options.GetDefinition(definitionName) is EntityTypeDefinitionWithPolicy policyOptions)
            return await CheckAnyOfPoliciesAsync(policyOptions.UpdatePolicies, ignoreUnauthorizedException);

        return false;
    }

    public virtual async Task<bool> CheckDeletePoliciesAsync([NotNull] string definitionName, bool ignoreUnauthorizedException = false)
    {
        if (Options.GetDefinition(definitionName) is EntityTypeDefinitionWithPolicy policyOptions)
            return await CheckAnyOfPoliciesAsync(policyOptions.DeletePolicies, ignoreUnauthorizedException);

        return false;
    }

    protected virtual async Task<bool> CheckAnyOfPoliciesAsync([NotNull] IEnumerable<string> policies, bool ignoreUnauthorizedException = false)
    {
        if (policies == null || !policies.Any())
            return true;

        if (policies.Any(x => x == EntityTypeDefinitionWithPolicy.Anonymous))
            return true;

        if (policies.Any(x => x == EntityTypeDefinitionWithPolicy.Authorize) && CurrentUser.IsAuthenticated)
            return true;

        foreach (var policy in policies)
        {
            if (policy.StartsWith("Role_"))
            {
                if (CurrentUser.IsInRole(policy["Role_".Length..]))
                    return true;
            }
            else if (await AuthorizationService.IsGrantedAsync(policy))
                return true;
        }

        if (ignoreUnauthorizedException)
            return false;

        throw new AbpAuthorizationException();
    }
}