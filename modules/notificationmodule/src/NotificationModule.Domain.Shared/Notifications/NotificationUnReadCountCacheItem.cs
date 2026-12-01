using System;

namespace NotificationModule.Notifications;

[Serializable]
public class NotificationUnReadCountCacheItem
{
    public long Count { get; set; }
}
