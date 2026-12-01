using Volo.Abp.Settings;

namespace BaseModule.Settings;

public class BaseModuleSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(
                name: BaseModuleSettings.UserDeviceLanguage,
                defaultValue: "en",
                isInherited: true,
                isVisibleToClients: true));
    }
}
