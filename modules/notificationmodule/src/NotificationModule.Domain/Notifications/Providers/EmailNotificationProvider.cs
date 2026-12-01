using BaseModule.Localization;
using BaseModule.Notifications;
using Microsoft.Extensions.Localization;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;
using Volo.Abp.Emailing.Templates;
using Volo.Abp.Identity;
using Volo.Abp.TextTemplating;

namespace NotificationModule.Notifications.Providers;

public class EmailNotificationProvider : INotificationProvider, ITransientDependency
{
    public NotificationChannel Channel => NotificationChannel.Email;

    private readonly ITemplateRenderer TemplateRenderer;
    private readonly ITemplateDefinitionManager TemplateDefinitionManager;
    private readonly IEmailSender EmailSender;
    private readonly IStringLocalizer<BaseModuleResource> L;
    private readonly IIdentityUserRepository _identityUserRepository;

    public EmailNotificationProvider(
        ITemplateRenderer templateRenderer,
        ITemplateDefinitionManager templateDefinitionManager,
        IEmailSender emailSender,
        IStringLocalizer<BaseModuleResource> l,
        IIdentityUserRepository identityUserRepository)
    {
        TemplateRenderer = templateRenderer;
        TemplateDefinitionManager = templateDefinitionManager;
        EmailSender = emailSender;
        L = l;
        _identityUserRepository = identityUserRepository;
    }

    public async Task HandleAsync(Notification notification)
    {
        if (!notification.IdentityUserId.HasValue)
            return;

        var user = await _identityUserRepository.FindAsync(notification.IdentityUserId.Value);

        var emailContent = await TemplateRenderer.RenderAsync(
            $"NotificationType.{notification.NotificationType}",
            new
            {
                title = notification.Title,
                body = notification.Body,
                properties = notification.Properties
                //.Select(x => $"<strong>{x.Key}:</strong> {x.Value}")
                //.JoinAsString(", <br/>"),
            },
            Thread.CurrentThread.CurrentCulture.Name,
            globalContext: (await TemplateDefinitionManager.GetAsync(StandardEmailTemplates.Layout)).Properties
        );

        await EmailSender.QueueAsync(user.Email, notification.Title, emailContent);

        return;
    }
}
