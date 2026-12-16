namespace EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;

public static class RepeaterDynamicFieldTypeProviderKey
{
    public static string Name { get; set; } = "Repeater";
    public static string LocalizationItemKey { get; set; } = "DynamicFieldType.Repeater";

    /// <summary>
    /// Reserved key in each Repeater section that holds the section's stable id.
    /// It keeps per-section data (such as File Box attachments) attached to the right section when sections are added, removed or reordered.
    /// </summary>
    public static string SectionIdKey { get; set; } = "_sectionId";
}