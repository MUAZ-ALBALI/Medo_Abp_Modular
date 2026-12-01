using NotificationModule.Sms;

namespace NotificationModule.Web.Pages.Notification.Sms;

public class IndexModel : NotificationModulePageModel
{
    public GetSmsFilterListDto SmsFilterList { get; set; }

    public void OnGet()
    {
    }
}
