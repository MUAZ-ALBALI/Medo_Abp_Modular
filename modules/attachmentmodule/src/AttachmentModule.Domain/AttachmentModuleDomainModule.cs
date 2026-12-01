using AttachmentModule.Attachments;
using AttachmentModule.Localization;
using BaseModule;
using BaseModule.Notifications;
using Volo.Abp.Commercial.SuiteTemplates;
using Volo.Abp.Domain;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(AttachmentModuleDomainSharedModule)
)]
public class AttachmentModuleDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDistributedEntityEventOptions>(options =>
        {
            //https://abp.io/docs/latest/framework/infrastructure/event-bus/distributed#configuration
            options.AutoEventSelectors.Add<Attachment>();
            options.EtoMappings.Add<Attachment, AttachmentEto>();
        });

        Configure<NotificationTypeOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new NotificationTypeDefinition(
                    name: AttachmentNotificationType.AttachmentProcessFiles,
                    localizationKey: "NotificationType.AttachmentProcessFiles",
                    order: 2,
                    layout: "Abp.StandardEmailTemplates.Layout",//StandardEmailTemplates.Layout,
                    localizationResource: typeof(AttachmentModuleResource),
                    virtualFilePath: $"/Notifications/TextTemplates/{AttachmentNotificationType.AttachmentProcessFiles}.tpl",
                    multiTenancySides: MultiTenancySides.Host,
                    defaultAllowedChannels:
                    [
                        NotificationChannel.Push,
                    ]));
        });
    }
}
