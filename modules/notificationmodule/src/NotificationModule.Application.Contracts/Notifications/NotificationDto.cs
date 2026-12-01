using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace NotificationModule.Notifications;

public class NotificationDto : CreationAuditedEntityDto<Guid>
{
    public string Title { get; set; }
    public string Body { get; set; }

    public bool IsRead { get; set; }

    public string NotificationType { get; set; }

    public string EntityId { get; set; }

    public Dictionary<string, string> Properties { get; set; } = [];
}
