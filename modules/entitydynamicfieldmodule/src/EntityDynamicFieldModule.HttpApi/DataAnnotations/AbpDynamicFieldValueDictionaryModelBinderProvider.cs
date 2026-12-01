using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using Volo.Abp.AspNetCore.Mvc.ModelBinding;

namespace EntityDynamicFieldModule.DataAnnotations;

public class AbpDynamicFieldValueDictionaryModelBinderProvider : IModelBinderProvider
{
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Metadata.ModelType != typeof(DynamicFieldValue))
        {
            return null;
        }

        if (context.Metadata.ContainerType == null || !context.Metadata.ContainerType.IsAssignableTo<IHasDynamicFields>())
        {
            return null;
        }

        var binderType = typeof(DictionaryModelBinder<string, object>);
        var keyBinder = context.CreateBinder(context.MetadataProvider.GetMetadataForType(typeof(string)));
        var valueBinder = new AbpExtraPropertyModelBinder(context.Metadata.ContainerType);
        var loggerFactory = context.Services.GetRequiredService<ILoggerFactory>();
        var mvcOptions = context.Services.GetRequiredService<IOptions<MvcOptions>>().Value;

        return (IModelBinder)Activator.CreateInstance(
            binderType,
            keyBinder,
            valueBinder,
            loggerFactory,
            true /* allowValidatingTopLevelNodes */,
            mvcOptions);
    }
}
