using System;
using System.Collections.Generic;
using Volo.Abp.MultiTenancy;

namespace BaseModule.Notifications;

[Serializable]
public class SendNotificationEto : IMultiTenant
{
    public SendNotificationEto(Guid? tenantId, Guid? identityUserId,
        string title, string body,
        string notificationType, string entityId,
        Dictionary<string, string> properties = default)
    {
        TenantId = tenantId;
        IdentityUserId = identityUserId;
        Title = title;
        Body = body;
        NotificationType = notificationType;
        EntityId = entityId;
        Properties = properties;
    }

    public Guid? TenantId { get; set; }

    public Guid? IdentityUserId { get; set; }

    public string Title { get; set; }
    public string Body { get; set; }

    public string NotificationType { get; set; }
    public string EntityId { get; set; }

    public Dictionary<string, string> Properties { get; set; } = [];
}