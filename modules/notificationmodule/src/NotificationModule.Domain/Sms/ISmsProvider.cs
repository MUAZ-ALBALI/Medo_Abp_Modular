using System.Threading.Tasks;
using Volo.Abp.Sms;

namespace NotificationModule.Sms;

public interface ISmsProvider
{
    string Name { get; }
    Task SendAsync(SmsMessage smsMessage);
}