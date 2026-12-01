namespace EntityDynamicFieldModule;

public static class EntityDynamicFieldModuleDbProperties
{
    public static string DbTablePrefix { get; set; } = "EntityDynamicFieldModule_";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "EntityDynamicFieldModule";
}
