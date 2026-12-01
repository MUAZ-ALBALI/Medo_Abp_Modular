using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Json;

namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes;

public abstract class DynamicFieldTypeProviderBase : IDynamicFieldTypeProvider
{
    public IAbpLazyServiceProvider LazyServiceProvider { get; set; }

    protected IJsonSerializer JsonSerializer => LazyServiceProvider.LazyGetRequiredService<IJsonSerializer>();

    public abstract Task ValidateTemplateAsync(IEntityDynamicFieldMetadata metadata);

    public abstract Task ValidateValueAsync(IEntityDynamicFieldMetadata metadata, IHasDynamicFields dynamicFieldValues);

    public abstract Task<object> CreateConfigurationsObjectOrNullAsync();

    public virtual TConfigurations GetConfigurations<TConfigurations>(IEntityDynamicFieldMetadata metadata)
    {
        return JsonSerializer.Deserialize<TConfigurations>(metadata.Configurations.IsNullOrWhiteSpace()
            ? "{}"
            : metadata.Configurations);
    }
}