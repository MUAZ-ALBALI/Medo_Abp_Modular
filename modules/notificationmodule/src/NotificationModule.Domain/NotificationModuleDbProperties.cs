namespace NotificationModule;

public static class NotificationModuleDbProperties
{
    public static string DbTablePrefix { get; set; } = "NotificationModule_";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "NotificationModule";
}
