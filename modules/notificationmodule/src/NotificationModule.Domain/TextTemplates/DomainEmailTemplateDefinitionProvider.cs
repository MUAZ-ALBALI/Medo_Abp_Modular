using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using NotificationModule.Localization;
using System;
using Volo.Abp.Emailing.Templates;
using Volo.Abp.Localization;
using Volo.Abp.TextTemplating;

namespace NotificationModule.TextTemplates;

public class DomainEmailTemplateDefinitionProvider : TemplateDefinitionProvider
{
    private readonly IConfiguration _configuration;
    private readonly IStringLocalizer<NotificationModuleResource> L;

    public DomainEmailTemplateDefinitionProvider(IConfiguration configuration,
        IStringLocalizer<NotificationModuleResource> l)
    {
        _configuration = configuration;
        L = l;
    }

    public override void Define(ITemplateDefinitionContext context)
    {
        //Layout
        var layoutTemplate = context.GetOrNull(StandardEmailTemplates.Layout);
        layoutTemplate.LocalizationResourceName = LocalizationResourceNameAttribute.GetName(typeof(NotificationModuleResource));
        layoutTemplate
            .WithVirtualFilePath(
                "/TextTemplates/Layout.tpl",
                isInlineLocalized: true
            )
            .WithProperty("current_year", DateTime.UtcNow.Year)
            .WithProperty("web_url", _configuration.GetValue<string>("App:SelfUrl"))
            .WithProperty("app_name", L["AppName"]);

        //Message
        var messageTemplate = context.GetOrNull(StandardEmailTemplates.Message);
        messageTemplate.LocalizationResourceName = LocalizationResourceNameAttribute.GetName(typeof(NotificationModuleResource));
        messageTemplate.WithVirtualFilePath("/TextTemplates/Message.tpl", isInlineLocalized: true);
    }
}