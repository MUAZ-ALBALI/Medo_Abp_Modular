namespace BaseModule.Cache;

public interface ICacheableEntity
{
    string[] CacheKeys { get; }
}
