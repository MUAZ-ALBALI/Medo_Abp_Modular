using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.AspNetCore.Mvc.DataAnnotations;

namespace BaseModule.DataAnnotations;

public class CustomAbpValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
{
    private readonly AbpValidationAttributeAdapterProvider _defaultAdapter;

    public CustomAbpValidationAttributeAdapterProvider(AbpValidationAttributeAdapterProvider defaultAdapter)
    {
        _defaultAdapter = defaultAdapter;
    }

    public virtual IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer stringLocalizer)
    {
        var type = attribute.GetType();

        if (typeof(RequiredAttribute).IsAssignableFrom(type))
        {
            return new CustomRequiredAttributeAdapter((RequiredAttribute)attribute, stringLocalizer);
        }

        return _defaultAdapter.GetAttributeAdapter(attribute, stringLocalizer);
    }
}