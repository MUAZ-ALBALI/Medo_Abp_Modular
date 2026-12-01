using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Collections.Generic;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers;

namespace BaseModule.Web.TagHelpers;

[HtmlTargetElement(Attributes = "attributes")]
public class AttributesTagHelper : AbpTagHelper
{
    public Dictionary<string, string> Attributes { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        foreach (var attr in Attributes)
        {
            output.Attributes.SetAttribute(attr.Key, attr.Value);
        }
    }
}