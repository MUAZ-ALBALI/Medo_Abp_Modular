using Volo.Abp.Settings;

namespace Medo.Settings;

public class MedoSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(MedoSettings.MySetting1));
    }
}
