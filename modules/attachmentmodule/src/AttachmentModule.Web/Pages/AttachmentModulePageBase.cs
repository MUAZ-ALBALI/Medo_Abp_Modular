using AttachmentModule.Localization;
using Core.MultiLingual;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using Microsoft.Extensions.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.Layout;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Settings;
using Volo.Abp.Threading;

namespace AttachmentModule.Web.Pages;

public abstract class AttachmentModulePageBase : AbpPage
{
    [RazorInject]
    public ILanguageProvider LanguageProvider { get; set; }

    [RazorInject]
    public ISettingProvider SettingProvider { get; set; }

    [RazorInject]
    public IHtmlLocalizer<AttachmentModuleResource> L { get; set; }

    [RazorInject]
    public IStringLocalizer<AttachmentModuleResource> LS { get; set; }

    [RazorInject]
    public IAuthorizationService Authorization { get; set; }

    [RazorInject]
    public ICurrentTenant CurrentTenant { get; set; }

    [RazorInject]
    public IPageLayout PageLayout { get; set; }

    public string DefaultLanguage
    { get { return AsyncHelper.RunSync(async () => (await LanguageProvider.GetDefaultCultureAsync(SettingProvider))).CultureName; } }
}
