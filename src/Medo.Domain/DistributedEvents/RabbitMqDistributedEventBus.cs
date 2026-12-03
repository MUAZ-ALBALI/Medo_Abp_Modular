using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.Local;
using Volo.Abp.EventBus.RabbitMq;
using Volo.Abp.Guids;
using Volo.Abp.MultiTenancy;
using Volo.Abp.RabbitMQ;
using Volo.Abp.Timing;
using Volo.Abp.Tracing;
using Volo.Abp.Uow;

namespace Medo.DistributedEvents;

//Custom For Medo
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IDistributedEventBus), typeof(CustomRabbitMqDistributedEventBus), typeof(IRabbitMqDistributedEventBus))]
public class CustomRabbitMqDistributedEventBus : Volo.Abp.EventBus.RabbitMq.RabbitMqDistributedEventBus, ISingletonDependency
{
    private readonly ICurrentTenant _currentTenant;

    public CustomRabbitMqDistributedEventBus(
        IOptions<AbpRabbitMqEventBusOptions> options,
        IConnectionPool connectionPool,
        IRabbitMqSerializer serializer,
        IServiceScopeFactory serviceScopeFactory,
        IOptions<AbpDistributedEventBusOptions> distributedEventBusOptions,
        IRabbitMqMessageConsumerFactory messageConsumerFactory,
        ICurrentTenant currentTenant,
        IUnitOfWorkManager unitOfWorkManager,
        IGuidGenerator guidGenerator,
        IClock clock,
        IEventHandlerInvoker eventHandlerInvoker,
        ILocalEventBus localEventBus,
        ICorrelationIdProvider correlationIdProvider)
        : base(
            options,
            connectionPool,
            serializer,
            serviceScopeFactory,
            distributedEventBusOptions,
            messageConsumerFactory,
            currentTenant,
            unitOfWorkManager,
            guidGenerator,
            clock,
            eventHandlerInvoker,
            localEventBus,
            correlationIdProvider)
    {
        _currentTenant = currentTenant;
    }

    protected override async Task<bool> AddToOutboxAsync(Type eventType, object eventData)
    {
        using (_currentTenant.Change(null))
        {
            return await base.AddToOutboxAsync(eventType, eventData);
        }
    }
}
