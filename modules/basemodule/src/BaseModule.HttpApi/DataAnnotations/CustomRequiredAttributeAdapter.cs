using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;

namespace BaseModule.DataAnnotations;

public sealed class CustomRequiredAttributeAdapter : AttributeAdapterBase<RequiredAttribute>
{
    private readonly IStringLocalizer _stringLocalizer;

    /// <summary>
    /// Initializes a new instance of <see cref="CustomRequiredAttributeAdapter"/>.
    /// </summary>
    /// <param name="attribute">The <see cref="RequiredAttribute"/>.</param>
    /// <param name="stringLocalizer">The <see cref="IStringLocalizer"/>.</param>
    public CustomRequiredAttributeAdapter(RequiredAttribute attribute, IStringLocalizer stringLocalizer)
        : base(attribute, stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
    }

    public override void AddValidation(ClientModelValidationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-required", GetErrorMessage(context));
    }

    public override string GetErrorMessage(ModelValidationContextBase validationContext)
    {
        ArgumentNullException.ThrowIfNull(validationContext);

        return GetErrorMessages(validationContext.ModelMetadata, validationContext.ModelMetadata.GetDisplayName());
    }

    private string GetErrorMessages(ModelMetadata modelMetadata, params object[] arguments)
    {
        ArgumentNullException.ThrowIfNull(modelMetadata);

        if (string.IsNullOrEmpty(Attribute.ErrorMessage) &&
            string.IsNullOrEmpty(Attribute.ErrorMessageResourceName) &&
            Attribute.ErrorMessageResourceType == null)
            Attribute.ErrorMessage ??= "The {0} field is required.";

        if (_stringLocalizer != null &&
            !string.IsNullOrEmpty(Attribute.ErrorMessage) &&
            string.IsNullOrEmpty(Attribute.ErrorMessageResourceName) &&
            Attribute.ErrorMessageResourceType == null)
        {
            return _stringLocalizer[Attribute.ErrorMessage, arguments];
        }

        return Attribute.FormatErrorMessage(modelMetadata.GetDisplayName());
    }
}