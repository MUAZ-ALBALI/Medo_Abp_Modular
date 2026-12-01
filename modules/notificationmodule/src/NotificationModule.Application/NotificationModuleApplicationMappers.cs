using NotificationModule.Notifications;
using NotificationModule.Sms;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace NotificationModule;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class NotificationMapper : MapperBase<Notification, NotificationDto>
{
    public override partial NotificationDto Map(Notification source);
    public override partial void Map(Notification source, NotificationDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class SmsMapper : MapperBase<Sms.Sms, SmsDto>
{
    public override partial SmsDto Map(Sms.Sms source);
    public override partial void Map(Sms.Sms source, SmsDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class SmsEtoMapper : MapperBase<Sms.Sms, SmsEto>
{
    public override partial SmsEto Map(Sms.Sms source);
    public override partial void Map(Sms.Sms source, SmsEto destination);
}