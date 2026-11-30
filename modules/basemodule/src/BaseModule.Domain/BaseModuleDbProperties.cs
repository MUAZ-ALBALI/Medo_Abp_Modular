namespace BaseModule;

public static class BaseModuleDbProperties
{
    public static string DbTablePrefix { get; set; } = "BaseModule";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "BaseModule";
}
