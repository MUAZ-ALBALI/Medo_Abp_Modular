namespace EntityDynamicFieldModule.Cache;

public class EntityDynamicFieldsCacheKey
{
    /// <summary>
    /// {0}: entity name, {1}: whether soft deleted fields are included (True/False).
    /// </summary>
    public const string EntityDynamicFields = "EntityDynamicFields_List_{0}_{1}";
}
