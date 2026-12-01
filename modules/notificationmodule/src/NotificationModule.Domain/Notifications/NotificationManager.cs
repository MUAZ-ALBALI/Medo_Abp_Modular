using NotificationModule.Notifications.Providers;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;

namespace NotificationModule.Notifications;

public class NotificationManager : DomainService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IEnumerable<INotificationProvider> _providers;
    private readonly ISettingProvider _settingProvider;

    public NotificationManager(
        INotificationRepository notificationRepository,
        IEnumerable<INotificationProvider> providers,
        ISettingProvider settingProvider)
    {
        _notificationRepository = notificationRepository;
        _providers = providers;
        _settingProvider = settingProvider;
    }

    public virtual async Task SendAsync(Notification notification)
    {
        await _notificationRepository.InsertAsync(notification);

        if (_providers != null)
            foreach (var provider in _providers)
                if (await _settingProvider.IsTrueAsync(string.Format(NotificationSettings.Provider.IsEnabled, notification.NotificationType, provider.Channel)))
                    await provider.HandleAsync(notification);
    }
}
