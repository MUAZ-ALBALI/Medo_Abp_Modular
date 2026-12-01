namespace AttachmentModule;

public static class AttachmentModuleDbProperties
{
    public static string DbTablePrefix { get; set; } = "AttachmentModule_";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "AttachmentModule";
}
