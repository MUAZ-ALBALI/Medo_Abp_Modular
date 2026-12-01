namespace EntityDynamicFieldModule.Settings;

public static class EntityDynamicFieldModuleSettings
{
    public const string Prefix = "EntityDynamicFieldModule";

    //TODO: remove it from settings and add it as EntityDynamicField feature
    public class Setting
    {
        private const string SettingPrefix = Prefix + ".Setting";

        public const string IsEnabled = SettingPrefix + ".{0}.IsEnabled";
        public const string AllowedFieldsCount = SettingPrefix + ".{0}.AllowedFieldsCount";
    }
}
