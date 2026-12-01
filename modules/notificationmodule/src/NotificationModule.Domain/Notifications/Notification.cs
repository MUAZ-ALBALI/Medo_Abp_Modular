using BaseModule.Cache;
using NotificationModule.Cache;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace NotificationModule.Notifications;

public class Notification : CreationAuditedEntity<Guid>, IMultiTenant, ICacheableEntity
{
    public Notification(Guid? tenantId, Guid? identityUserId,
        string title, string body,
        [NotNull] string notificationType, string entityId,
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

    public string[] CacheKeys => [string.Format(NotificationsCacheKey.Notification_UnReadCountByUserId, IdentityUserId)];
    public Guid? TenantId { get; set; }

    public Guid? IdentityUserId { get; set; }

    public string Title { get; set; }
    public string Body { get; set; }

    public bool IsRead { get; set; }

    [Required]
    public string NotificationType { get; set; }
    public string EntityId { get; set; }

    public Dictionary<string, string> Properties { get; set; } = [];
}
