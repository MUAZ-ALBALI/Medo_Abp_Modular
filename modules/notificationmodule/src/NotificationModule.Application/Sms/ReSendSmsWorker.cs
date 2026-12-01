using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.BackgroundWorkers.Hangfire;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Settings;
using Volo.Abp.Sms;
using Volo.Abp.Uow;

namespace NotificationModule.Sms;

public class ReSendSmsWorker : HangfireBackgroundWorkerBase
{
    private readonly ITenantStore _tenantStore;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISmsRepository _smsRepository;
    private readonly ISmsSender _smsSender;
    private readonly ISettingProvider _settingProvider;

    private const int _interval = 5;

    public ReSendSmsWorker(
        ITenantStore tenantStore,
        ICurrentTenant currentTenant,
        ISmsRepository smsRepository,
        ISmsSender smsSender,
        ISettingProvider settingProvider)
    {
        Queue = "notifications";
        CronExpression = $"*/{_interval} * * * *"; //Cron.MinuteInterval(Interval);
        RecurringJobId = nameof(ReSendSmsWorker);

        _tenantStore = tenantStore;
        _currentTenant = currentTenant;
        _smsRepository = smsRepository;
        _smsSender = smsSender;
        _settingProvider = settingProvider;
    }

    public override async Task DoWorkAsync(CancellationToken cancellationToken = default)
    {
        var tenants = (await _tenantStore.GetListAsync()).Where(x => x.IsActive).Select(x => (x?.Id, x.Name)).ToList();
        tenants.Insert(0, (null, null));

        foreach (var (tenantId, tenantName) in tenants)
        {
            await DoAsync(tenantId, tenantName, cancellationToken);
        }
    }

    private async Task DoAsync(Guid? tenantId, string tenantName, CancellationToken cancellationToken = default)
    {
        using (var tenantDispose = _currentTenant.Change(tenantId, tenantName))
        {
            if (!await _settingProvider.IsTrueAsync(name: SmsSettings.Setting.IsEnabled))
                return;

            var hasMore = false;

            using (var uow = LazyServiceProvider.LazyGetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true, isTransactional: true))
            {
                Logger.LogInformation($"{nameof(ReSendSmsWorker)} will Re-Send sms. for{(tenantId.HasValue ? " Tenant: " + tenantName : "Host")}, Id: {tenantId}.");

                var maxAttempts = await _settingProvider.GetAsync<int>(name: SmsSettings.Setting.MaxAttempts);

                (var failed_sms_list, var count) = await _smsRepository.GetListAsync(null, status: SmsStatus.Failed, maxAttempts: maxAttempts,
                    maxResultCount: 100,
                    cancellationToken: cancellationToken);

                if (failed_sms_list.Count > 0)
                {
                    hasMore = count > failed_sms_list.Count;

                    foreach (var failed_sms in failed_sms_list)
                    {
                        var smsMessage = new SmsMessage(failed_sms.PhoneNumber, failed_sms.Text);
                        smsMessage.Properties["Id"] = failed_sms.Id;
                        smsMessage.Properties["TenantId"] = failed_sms.TenantId;
                        await _smsSender.SendAsync(smsMessage);
                    }
                }

                Logger.LogInformation($"{nameof(ReSendSmsWorker)} has finished Re-Send sms. for{(tenantId.HasValue ? " Tenant: " + tenantName : "")}, Id: {tenantId}.");

                await uow.SaveChangesAsync(cancellationToken);
                await uow.CompleteAsync(cancellationToken);
            }

            if (hasMore)
                await DoAsync(tenantId, tenantName, cancellationToken);
        }
    }
}
