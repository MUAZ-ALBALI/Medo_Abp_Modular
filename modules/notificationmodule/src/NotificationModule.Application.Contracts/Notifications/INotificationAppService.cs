using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace NotificationModule.Notifications;

//[RemoteService(IsEnabled = false)]
public interface INotificationAppService : IApplicationService
{
    Task<PagedResultDto<NotificationDto>> GetListAsync(GetNotificationFilterListDto input);

    Task<long> GetUnReadCountAsync();

    Task<bool> PostMarkAsReadAsync(Guid id);

    Task<bool> PostMarkAllAsReadAsync();

    Task<bool> SaveTokenAsync(string token);

    Task<bool> DeleteTokenAsync(string token);
}
