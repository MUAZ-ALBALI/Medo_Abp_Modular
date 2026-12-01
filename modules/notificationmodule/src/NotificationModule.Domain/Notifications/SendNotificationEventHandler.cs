using BaseModule.Notifications;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;

namespace NotificationModule.Notifications;

public class SendNotificationEventHandler :
    IDistributedEventHandler<SendNotificationEto>,
    ITransientDependency
{
    private readonly NotificationManager _notificationManager;
    public SendNotificationEventHandler(NotificationManager notificationManager)
    {
        _notificationManager = notificationManager;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(SendNotificationEto eventData)
    {
        await _notificationManager.SendAsync(new(eventData.TenantId,
            eventData.IdentityUserId,
            eventData.Title,
            eventData.Body,
            eventData.NotificationType,
            eventData.EntityId,
            eventData.Properties
        ));
    }
}
