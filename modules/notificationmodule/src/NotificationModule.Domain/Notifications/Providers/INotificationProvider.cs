using BaseModule.Notifications;
using System.Threading.Tasks;

namespace NotificationModule.Notifications.Providers;

public interface INotificationProvider
{
    NotificationChannel Channel { get; }
    Task HandleAsync(Notification notification);
}
