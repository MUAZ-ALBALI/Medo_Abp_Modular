namespace NotificationModule.Sms;

public static class SmsSettings
{
    private const string Prefix = "SmsSettings";

    public class Setting
    {
        private const string SettingPrefix = Prefix + ".Setting";

        public const string IsEnabled = SettingPrefix + ".IsEnabled";
        public const string MaxAttempts = SettingPrefix + ".MaxAttempts";
        public const string ApiKey = SettingPrefix + ".ApiKey";
        public const string ApiSecret = SettingPrefix + ".ApiSecret";

        public const string ActiveProvider = SettingPrefix + ".ActiveProvider";
    }
}
