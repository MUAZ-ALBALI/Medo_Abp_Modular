using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace NotificationModule.Sms;

public interface ISmsSettingsAppService : IApplicationService
{
    Task<SmsSettingsDto> GetAsync();

    Task UpdateAsync(SmsSettingsDto input);
}
