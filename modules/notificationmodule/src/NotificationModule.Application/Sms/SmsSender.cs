using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;
using Volo.Abp.Sms;

namespace NotificationModule.Sms;

public class SmsSender : ISmsSender, ITransientDependency
{
    private readonly ISmsRepository _smsRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISettingManager _settingManager;
    private readonly IEnumerable<ISmsProvider> _smsProviders;

    public SmsSender(
        ISmsRepository smsRepository,
        ICurrentTenant currentTenant,
        ISettingManager settingManager,
        IEnumerable<ISmsProvider> smsProviders)
    {
        _smsRepository = smsRepository;
        _currentTenant = currentTenant;
        _settingManager = settingManager;
        _smsProviders = smsProviders;
    }

    public virtual async Task SendAsync(SmsMessage smsMessage)
    {
        var id = Guid.Parse(smsMessage.Properties["Id"].ToString());
        var tenantId = smsMessage.Properties["TenantId"]?.ToString();

        using var tenantDispose = _currentTenant.Change(tenantId.IsNullOrEmpty() ? null : Guid.Parse(tenantId));

        var isEnabled = Convert.ToBoolean(_currentTenant.IsAvailable ?
            await _settingManager.GetOrNullForCurrentTenantAsync(SmsSettings.Setting.IsEnabled) :
            await _settingManager.GetOrNullGlobalAsync(SmsSettings.Setting.IsEnabled));
        if (!isEnabled)
            return;

        var activeSmsProvider = _currentTenant.IsAvailable ?
                await _settingManager.GetOrNullForCurrentTenantAsync(SmsSettings.Setting.ActiveProvider) :
                await _settingManager.GetOrNullGlobalAsync(SmsSettings.Setting.ActiveProvider);
        if (activeSmsProvider.IsNullOrWhiteSpace())
            return;

        var sms = await _smsRepository.GetAsync(id);
        sms.Attempt += 1;

        try
        {
            await _smsProviders.FirstOrDefault(x => x.Name == activeSmsProvider).SendAsync(smsMessage);

            sms.Status = SmsStatus.Sent;
        }
        catch (Exception ex)
        {
            sms.Status = SmsStatus.Failed;
            sms.Errors = [.. sms.Errors, ex.Message];
        }

        await _smsRepository.UpdateAsync(sms, autoSave: true);
    }
}
