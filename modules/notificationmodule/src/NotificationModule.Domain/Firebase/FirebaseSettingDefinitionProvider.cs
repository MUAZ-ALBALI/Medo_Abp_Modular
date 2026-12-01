using Volo.Abp.Reflection;
using Volo.Abp.Settings;

namespace NotificationModule.Firebase;

public class FirebaseSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        var properties_SettingsFirebase = ReflectionHelper.GetPublicConstantsRecursively(typeof(FirebaseSettings.Setting));
        foreach (var prop in properties_SettingsFirebase)
            context.Add(
                new SettingDefinition(
                    name: prop,
                    defaultValue: "",
                    isInherited: false,
                    isVisibleToClients: true));
    }
}
