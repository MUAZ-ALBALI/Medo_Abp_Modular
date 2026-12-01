using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace NotificationModule.UserDevices;

public class UserDevice : CreationAuditedEntity<Guid>, IMultiTenant
{
    public UserDevice() { }
    public UserDevice(Guid? tenantId, Guid identityUserId,
        string token)
    {
        TenantId = tenantId;
        IdentityUserId = identityUserId;
        Token = token;
    }

    public Guid? TenantId { get; set; }

    [Required]
    public Guid IdentityUserId { get; set; }

    /// <summary>
    /// FID: Firebase Installation ID get from js
    /// </summary>
    public string Token { get; set; }
}
