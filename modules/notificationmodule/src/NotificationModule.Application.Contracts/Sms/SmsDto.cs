using System;
using Volo.Abp.Application.Dtos;

namespace NotificationModule.Sms;

public class SmsDto : AuditedEntityDto<Guid>
{
    public string PhoneNumber { get; set; }

    public string Text { get; set; }

    [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
    public SmsStatus Status { get; set; }

    public int Attempt { get; set; }

    public string[] Errors { get; set; }
}
