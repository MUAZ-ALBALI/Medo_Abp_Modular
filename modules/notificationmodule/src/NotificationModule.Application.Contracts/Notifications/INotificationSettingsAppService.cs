using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace NotificationModule.Notifications;

public interface INotificationSettingsAppService : IApplicationService
{
    Task<NotificationSettingsDto> GetAsync();

    Task UpdateAsync(NotificationSettingsDto input);
}
