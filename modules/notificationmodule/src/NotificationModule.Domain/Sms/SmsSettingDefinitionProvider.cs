using System;
using System.Linq;
using Volo.Abp.Reflection;
using Volo.Abp.Settings;

namespace NotificationModule.Sms;

public class SmsSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        var properties_SettingsSms = ReflectionHelper.GetPublicConstantsRecursively(typeof(SmsSettings.Setting));

        foreach (var prop in properties_SettingsSms)
            context.Add(
                new SettingDefinition(
                    name: prop,
                    defaultValue: prop == SmsSettings.Setting.IsEnabled ? "false" : (prop == SmsSettings.Setting.MaxAttempts ? "1" : ""),
                    isInherited: false,
                    isVisibleToClients: new[] { SmsSettings.Setting.IsEnabled, SmsSettings.Setting.MaxAttempts }.Contains(prop)));
    }
}
