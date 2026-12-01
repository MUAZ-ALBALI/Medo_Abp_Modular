using Core.EntityTypeDefinition;
using JetBrains.Annotations;
using System;
using Volo.Abp.MultiTenancy;

namespace BaseModule.Notifications;

public class NotificationTypeOptions : EntityTypeOptions<NotificationTypeDefinition>
{
}

public class NotificationTypeDefinition : EntityTypeDefinition
{
    public NotificationTypeDefinition(
        [NotNull] string name,
        [CanBeNull] string localizationKey,
        int order,
        string layout,
        [NotNull] Type localizationResource,
        [NotNull] string virtualFilePath,
        MultiTenancySides multiTenancySides,
        NotificationChannel[] defaultAllowedChannels) : base(name, localizationKey, order)
    {
        Layout = layout;
        LocalizationResource = localizationResource;
        VirtualFilePath = virtualFilePath;
        MultiTenancySides = multiTenancySides;
        DefaultAllowedChannels = defaultAllowedChannels;
    }

    public string Layout { get; set; }
    public Type LocalizationResource { get; set; }
    public string VirtualFilePath { get; set; }

    public MultiTenancySides MultiTenancySides { get; set; }

    public NotificationChannel[] DefaultAllowedChannels { get; set; } = [];
}