namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.FileBox;

public static class FileBoxDynamicFieldTypeProviderKey
{
    public static string Name { get; set; } = "FileBox";
    public static string LocalizationItemKey { get; set; } = "DynamicFieldType.FileBox";

    public static string OwnerIdSeparator { get; set; } = "|";
    public static string FileIdSeparator { get; set; } = ",";
}