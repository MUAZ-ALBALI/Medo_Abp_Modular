using BaseModule;
using BaseModule.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NotificationModule.Localization;
using NotificationModule.Notifications;
using Volo.Abp.Commercial.SuiteTemplates;
using Volo.Abp.Domain;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.Emailing;
using Volo.Abp.Emailing.Templates;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Sms;

namespace NotificationModule;

[DependsOn(
    typeof(AbpSmsModule),
    typeof(AbpEmailingModule),
    typeof(BaseModuleDomainModule),
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(NotificationModuleDomainSharedModule)
)]
public class NotificationModuleDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        if (configuration.GetValue<bool>("GeneralConfig:EnableNullEmailSender"))
            context.Services.Replace(ServiceDescriptor.Singleton<IEmailSender, NullEmailSender>());

        if (configuration.GetValue<bool>("GeneralConfig:EnableNullSmsSender"))
            context.Services.Replace(ServiceDescriptor.Singleton<ISmsSender, NullSmsSender>());

        Configure<AbpDistributedEntityEventOptions>(options =>
        {
            options.AutoEventSelectors.Add<Sms.Sms>();
            options.EtoMappings.Add<Sms.Sms, Sms.SmsEto>();
        });

        Configure<NotificationTypeOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new NotificationTypeDefinition(
                    name: DefaultNotificationType.Information,
                    localizationKey: "NotificationType.Information",
                    order: 1,
                    layout: StandardEmailTemplates.Layout,
                    localizationResource: typeof(NotificationModuleResource),
                    virtualFilePath: $"/Notifications/TextTemplates/{DefaultNotificationType.Information}.tpl",
                    multiTenancySides: MultiTenancySides.Host,
                    defaultAllowedChannels:
                    [
                        NotificationChannel.Push,
                    ]));
        });
    }
}
