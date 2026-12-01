using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Sms;
using Volo.Abp.Uow;

namespace NotificationModule.Sms;

public class SmsEventHandler :
IDistributedEventHandler<EntityCreatedEto<SmsEto>>,
ITransientDependency
{
    private readonly ISmsSender _smsSender;

    public SmsEventHandler(ISmsSender smsSender)
    {
        _smsSender = smsSender;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityCreatedEto<SmsEto> eventData)
    {
        var smsMessage = new SmsMessage(eventData.Entity.PhoneNumber, eventData.Entity.Text);
        smsMessage.Properties["Id"] = eventData.Entity.Id;
        smsMessage.Properties["TenantId"] = eventData.Entity.TenantId;
        await _smsSender.SendAsync(smsMessage);
    }
}
