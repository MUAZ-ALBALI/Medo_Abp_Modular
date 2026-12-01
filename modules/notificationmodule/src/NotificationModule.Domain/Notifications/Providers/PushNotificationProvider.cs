using BaseModule.Notifications;
using NotificationModule.Firebase;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace NotificationModule.Notifications.Providers;

public class PushNotificationProvider : INotificationProvider, ITransientDependency
{
    public NotificationChannel Channel => NotificationChannel.Push;

    private readonly IFirebaseManager _firebaseManager;

    public PushNotificationProvider(IFirebaseManager firebaseManager)
    {
        _firebaseManager = firebaseManager;
    }

    public async Task HandleAsync(Notification notification)
    {
        await _firebaseManager.SendAsync(new FirebaseMessage()
        {
            TenantId = notification.TenantId,
            IdentityUserId = notification.IdentityUserId,
            Title = notification.Title,
            Body = notification.Body,
            NotificationType = notification.NotificationType,
            EntityId = notification.EntityId,
        });
    }
}