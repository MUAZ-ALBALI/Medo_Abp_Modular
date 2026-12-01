using BaseModule.Localization;
using BaseModule.Notifications;
using Microsoft.Extensions.Localization;
using NotificationModule.Sms;
using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace NotificationModule.Notifications.Providers;

public class SmsNotificationProvider : INotificationProvider, ITransientDependency
{
    public NotificationChannel Channel => NotificationChannel.Sms;

    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly ISmsRepository _smsRepository;
    private readonly IStringLocalizer<BaseModuleResource> L;
    public SmsNotificationProvider(
        IIdentityUserRepository identityUserRepository,
        ISmsRepository smsRepository,
        IStringLocalizer<BaseModuleResource> l)
    {
        _identityUserRepository = identityUserRepository;
        _smsRepository = smsRepository;
        L = l;
    }

    public async Task HandleAsync(Notification notification)
    {
        if (!notification.IdentityUserId.HasValue)
            return;

        var user = await _identityUserRepository.FindAsync(notification.IdentityUserId.Value);

        if (user.PhoneNumber.IsNullOrWhiteSpace())
            return;

        await _smsRepository.InsertAsync(new(user.PhoneNumber, notification.Title));

        return;
    }
}
