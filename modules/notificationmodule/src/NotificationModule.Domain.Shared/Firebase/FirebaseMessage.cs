using System;
using System.Collections.Generic;

namespace NotificationModule.Firebase;

public class FirebaseMessage
{
    public Guid? TenantId { get; set; }
    public Guid? IdentityUserId { get; set; }

    public string Title { get; set; }
    public string Body { get; set; }
    public string NotificationType { get; set; }
    public string EntityId { get; set; }
}

public class FCMResponse
{
    public long multicast_id { get; set; }
    public bool success { get; set; }
    public bool failure { get; set; }
    public int canonical_ids { get; set; }
    public List<FCMResult> results { get; set; }
}

public class FCMResult
{
    public string message_id { get; set; }
    public string error { get; set; }
}
