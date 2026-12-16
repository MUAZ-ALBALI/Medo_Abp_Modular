namespace EntityDynamicFieldModule.EntityDynamicFields;

public static class EntityDynamicFieldConsts
{
    public const string DynamicFieldValues_PropName = "DynamicFieldValues";

    public const int Name_StringLength = 128;
    public const int Description_StringLength = 1000;

    public const int Option_StringLength = 128;

    /// <summary>
    /// Deepest level a field can sit at. Root fields are level 1, the children of a root Repeater are level 2, and so on.
    /// </summary>
    public const int MaxNestingLevel = 5;
}
