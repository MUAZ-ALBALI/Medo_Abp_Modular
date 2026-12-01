using BaseModule.Notifications;
using System.Collections.Generic;

namespace NotificationModule.Notifications;

public class NotificationSettingsDto
{
    public List<NotificationSettingDto> NotificationSettings { get; set; }
}

public class NotificationSettingDto
{
    public string NotificationType { get; set; }
    public string EntityLocalizationKey { get; set; }

    public List<NotificationSettingChannelDto> NotificationSettingChannels { get; set; }

    public class NotificationSettingChannelDto
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        public NotificationChannel NotificationChannel { get; set; }

        public bool IsEnabled { get; set; }
    }
}
