using BaseModule.Attachments;
using BaseModule.Localization;
using Core.EntityTypeDefinition;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Localization;
using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers;

namespace BaseModule.Web.TagHelpers;

/// <summary>
/// Fine Uploader TagHelper
/// </summary>
[HtmlTargetElement("fine-uploader", TagStructure = TagStructure.WithoutEndTag)]
public class FineUploaderTagHelper : AbpTagHelper
{
    /// <summary>
    /// ViewContext
    /// </summary>
    [HtmlAttributeNotBound]
    [ViewContext]
    public ViewContext ViewContext { get; set; }

    #region Fields

    [HtmlAttributeName("asp-for")]
    public ModelExpression AspFor { get; set; }

    [HtmlAttributeName("ownerId")]
    public string OwnerId { get; set; }

    [HtmlAttributeName("attachmentOwner")]
    public string AttachmentOwner { get; set; }

    [HtmlAttributeName("onComplete")]
    public string OnComplete { get; set; }

    [HtmlAttributeName("onDeleteComplete")]
    public string OnDeleteComplete { get; set; }

    [HtmlAttributeName("thumbnailSize")]
    public int ThumbnailSize { get; set; }

    [HtmlAttributeName("readOnly")]
    public bool ReadOnly { get; set; }

    #endregion Fields

    public readonly IStringLocalizer<BaseModuleResource> _L;
    private readonly IEntityTypeDefinitionStore<AttachmentOptions> _attachmentOptionsStore;

    public FineUploaderTagHelper(IStringLocalizer<BaseModuleResource> L,
        IEntityTypeDefinitionStore<AttachmentOptions> attachmentOptionsStore)
    {
        _L = L;
        _attachmentOptionsStore = attachmentOptionsStore;
    }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(output);

        var scriptId = $"fineUploader_Id_{RandomHelper.GetRandom(100, 999)}{RandomHelper.GetRandom(100, 999)}";

        //tag details
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;

        var definition = _attachmentOptionsStore.Options.GetDefinition(AttachmentOwner);
        var IsGranted_Create = await _attachmentOptionsStore.CheckCreatePoliciesAsync(AttachmentOwner, ignoreUnauthorizedException: true);
        var IsGranted_Delete = await _attachmentOptionsStore.CheckDeletePoliciesAsync(AttachmentOwner, ignoreUnauthorizedException: true);
        if (!IsGranted_Create)
        {
            output.Content.AppendHtml($"<h6 class=\"text-muted\">{_L["You don't have access to add attachments"]}</h6>");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(OwnerId) || OwnerId == "0" || OwnerId == Guid.Empty.ToString())
            {
                output.Content.AppendHtml($"<h6 class=\"text-muted\">{_L["After saving, you can add {0}", _L[definition.LocalizationKey]]}</h6>");
            }
            else
            {
                output.Attributes.Add("id", scriptId);

                string inputUuids_name = null;
                if (AspFor != null)
                {
                    inputUuids_name = !string.IsNullOrWhiteSpace(ViewContext.ViewData.TemplateInfo.HtmlFieldPrefix) ?
                        ViewContext.ViewData.TemplateInfo.HtmlFieldPrefix + "." + AspFor.Name : AspFor.Name;
                }

                output.Content.AppendHtml(FineUploaderHtmlExtensions.GenerateFineUploader(scriptId, inputUuids_name,
                    OwnerId, AttachmentOwner, !ReadOnly && IsGranted_Create, !ReadOnly && IsGranted_Delete, OnComplete, OnDeleteComplete, ThumbnailSize));

                if (!ReadOnly && AspFor.Model is string[])
                {
                    foreach (var uuid in AspFor.Model as string[])
                    {
                        output.Content.AppendHtml($"<input name='{inputUuids_name}' id='{uuid}' type='hidden' value='{uuid}' />");
                    }
                }
            }
        }
    }
}

/// <summary>
/// HTML extensions
/// </summary>
public static class FineUploaderHtmlExtensions
{
    public static IHtmlContent GenerateFineUploader(string scriptId, string inputUuids_name,
        string ownerId, string attachmentOwner, bool isGranted_Upload, bool isGranted_Delete, string onComplete = null, string onDeleteComplete = null, int thumbnailSize = 0)
    {
        var scriptCallbackTag = new TagBuilder("script") { TagRenderMode = TagRenderMode.Normal };

        var scriptCallback = $@"
do_function_onDocumentReady_or_DOMContentLoaded(function () {{
initFineUploader('{scriptId}',
    '{inputUuids_name}',
    '{ownerId}',
    '{attachmentOwner}',
    {isGranted_Upload.ToString().ToLower()},
    {isGranted_Delete.ToString().ToLower()},
    {(string.IsNullOrWhiteSpace(onComplete) ? "function(){}" : onComplete)},
    {(string.IsNullOrWhiteSpace(onDeleteComplete) ? "function(){}" : onDeleteComplete)},
    {(thumbnailSize == 0 ? 200 : thumbnailSize)});
}});
";

        scriptCallbackTag.InnerHtml.AppendHtml(scriptCallback);

        using var writer = new StringWriter();
        scriptCallbackTag.WriteTo(writer, HtmlEncoder.Default);
        var htmlOutput = writer.ToString();
        return new HtmlString(htmlOutput);
    }
}