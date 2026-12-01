namespace NotificationModule.Firebase;

public static class FirebaseSettings
{
    private const string Prefix = "FirebaseSettings";

    public class Setting
    {
        private const string SettingPrefix = Prefix + ".Setting";

        public const string ApiKey = SettingPrefix + ".ApiKey";
        public const string AuthDomain = SettingPrefix + ".AuthDomain";
        public const string ProjectId = SettingPrefix + ".ProjectId";
        public const string StorageBucket = SettingPrefix + ".StorageBucket";
        public const string MessagingSenderId = SettingPrefix + ".MessagingSenderId";
        public const string AppId = SettingPrefix + ".AppId";
        public const string MeasurementId = SettingPrefix + ".MeasurementId";
        public const string VapidKey = SettingPrefix + ".VapidKey";

        public const string CredentialFileBlobId = SettingPrefix + ".CredentialFileBlobId";

        public const string IsEnabled = SettingPrefix + ".IsEnabled";
    }
}