using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace NotificationModule.Sms;

public class Sms : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Sms(string phoneNumber, string text)
    {
        PhoneNumber = phoneNumber;
        Text = text;
        Status = SmsStatus.Pending;
    }

    public Guid? TenantId { get; set; }

    [Required]
    public string PhoneNumber { get; set; }

    [Required]
    public string Text { get; set; }

    public SmsStatus Status { get; set; }

    public int Attempt { get; set; }

    public string[] Errors { get; set; } = [];
}

[Serializable]
public class SmsEto : IMultiTenant
{
    public Guid Id { get; set; }

    public Guid? TenantId { get; set; }

    public string PhoneNumber { get; set; }

    public string Text { get; set; }
}