namespace NotificationModule.Notifications;

public static class NotificationSettings
{
    private const string Prefix = "NotificationSettings";

    public class Provider
    {
        private const string ProviderPrefix = Prefix + ".{0}.Provider";

        public const string IsEnabled = ProviderPrefix + ".{1}.IsEnabled";
    }
}
