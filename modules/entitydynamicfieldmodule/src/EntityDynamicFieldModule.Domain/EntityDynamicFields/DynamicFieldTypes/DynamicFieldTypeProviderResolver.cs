using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;

public class DynamicFieldTypeProviderResolver : IDynamicFieldTypeProviderResolver, IScopedDependency
{
    protected IAbpLazyServiceProvider LazyServiceProvider { get; }
    protected DynamicFieldTypeOptions Options { get; }

    public DynamicFieldTypeProviderResolver(
        IAbpLazyServiceProvider lazyServiceProvider,
        IOptions<DynamicFieldTypeOptions> options)
    {
        LazyServiceProvider = lazyServiceProvider;
        Options = options.Value;
    }

    public IDynamicFieldTypeProvider Resolve(string providerName)
    {
        return (IDynamicFieldTypeProvider)LazyServiceProvider.GetRequiredService(Options.GetDefinition(providerName).ProviderType);
    }
}