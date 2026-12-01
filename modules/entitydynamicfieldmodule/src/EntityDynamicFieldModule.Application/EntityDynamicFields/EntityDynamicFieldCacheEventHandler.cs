using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.Uow;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldCacheEventHandler :
    ILocalEventHandler<EntityChangedEventData<EntityDynamicField>>,
    ITransientDependency
{
    private readonly IDistributedCache<List<EntityDynamicField>> _listEntityDynamicFieldCache;
    private readonly IDistributedCache<EntityDynamicField> _singleEntityDynamicFieldCache;
    public EntityDynamicFieldCacheEventHandler(
        IDistributedCache<List<EntityDynamicField>> listEntityDynamicFieldCache,
        IDistributedCache<EntityDynamicField> singleEntityDynamicFieldCache)
    {
        _listEntityDynamicFieldCache = listEntityDynamicFieldCache;
        _singleEntityDynamicFieldCache = singleEntityDynamicFieldCache;
    }

    [UnitOfWork]
    public virtual async Task HandleEventAsync(EntityChangedEventData<EntityDynamicField> eventData)
    {
        await _listEntityDynamicFieldCache.RemoveManyAsync(eventData.Entity.CacheKeys.Where(x => x.Contains("_List")));
        await _singleEntityDynamicFieldCache.RemoveManyAsync(eventData.Entity.CacheKeys.Where(x => !x.Contains("_List")));
    }
}