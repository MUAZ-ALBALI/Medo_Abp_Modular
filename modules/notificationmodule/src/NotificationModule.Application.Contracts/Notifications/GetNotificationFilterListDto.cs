using Volo.Abp.Application.Dtos;

namespace NotificationModule.Notifications;

public class GetNotificationFilterListDto : PagedAndSortedResultRequestDto
{
    public bool? IsRead { get; set; }
}
