using BaseModule.Notifications;
using Microsoft.Extensions.Options;
using Volo.Abp.TextTemplating;
using Volo.Abp.TextTemplating.Scriban;

namespace NotificationModule.Notifications.TextTemplates;

public class EmailTemplateDefinitionProvider : TemplateDefinitionProvider
{
    private readonly NotificationTypeOptions _options;

    public EmailTemplateDefinitionProvider(IOptions<NotificationTypeOptions> options)
    {
        _options = options.Value;
    }

    public override void Define(ITemplateDefinitionContext context)
    {
        foreach (var definition in _options.GetDefinitions())
            context.Add(
                new TemplateDefinition(
                    $"NotificationType.{definition.Name}",
                    layout: definition.Layout,
                    localizationResource: definition.LocalizationResource
                ).WithVirtualFilePath(definition.VirtualFilePath, isInlineLocalized: true)
                .WithScribanEngine());
    }
}