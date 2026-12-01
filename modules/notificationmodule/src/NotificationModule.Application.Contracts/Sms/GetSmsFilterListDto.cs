using BaseModule.GetListDtos;

namespace NotificationModule.Sms;

public class GetSmsFilterListDto : GetFilterListDto
{
    public SmsStatus? Status { get; set; }
}
