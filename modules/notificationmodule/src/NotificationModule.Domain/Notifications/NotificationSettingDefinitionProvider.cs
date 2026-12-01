using BaseModule.Notifications;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using Volo.Abp.Settings;

namespace NotificationModule.Notifications;

public class NotificationSettingDefinitionProvider : SettingDefinitionProvider
{
    private readonly NotificationTypeOptions _options;

    public NotificationSettingDefinitionProvider(IOptions<NotificationTypeOptions> options)
    {
        _options = options.Value;
    }

    public override void Define(ISettingDefinitionContext context)
    {
        foreach (var definition in _options.GetDefinitions())
            foreach (var channel in Enum.GetValues<NotificationChannel>())
                context.Add(
                    new SettingDefinition(
                        name: string.Format(NotificationSettings.Provider.IsEnabled, definition.Name, channel),
                        defaultValue: definition.DefaultAllowedChannels.Contains(channel) ? "true" : "false",
                        isInherited: false,
                        isVisibleToClients: true));

    }
}
