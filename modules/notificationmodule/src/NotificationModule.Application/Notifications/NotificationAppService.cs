using Microsoft.AspNetCore.Authorization;
using NotificationModule.UserDevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Auditing;
using Volo.Abp.Users;

namespace NotificationModule.Notifications;

[Authorize]
public class NotificationAppService : NotificationModuleAppService, INotificationAppService
{
    protected INotificationRepository _notificationRepository;
    protected IUserDeviceRepository _userDeviceRepository;

    public NotificationAppService(INotificationRepository notificationRepository,
        IUserDeviceRepository userDeviceRepository)
    {
        _notificationRepository = notificationRepository;
        _userDeviceRepository = userDeviceRepository;
    }

    public async Task<PagedResultDto<NotificationDto>> GetListAsync(GetNotificationFilterListDto input)
    {
        var queryable = await _notificationRepository.GetQueryableAsync();
        var query = queryable
            .WhereIf(input.IsRead.HasValue, x => x.IsRead == input.IsRead)
            .Where(x => !x.IdentityUserId.HasValue || x.IdentityUserId == CurrentUser.Id);

        var count = await AsyncExecuter.LongCountAsync(query);

        var pagedQuery = query
            .OrderBy(input.Sorting ?? nameof(Notification.CreationTime).ToLower() + " desc")
            .PageBy(input);
        var list = await AsyncExecuter.ToListAsync(pagedQuery);

        var result = ObjectMapper.Map<List<Notification>, List<NotificationDto>>(list);

        return new PagedResultDto<NotificationDto> { Items = result, TotalCount = count };
    }

    [DisableAuditing]
    public async Task<long> GetUnReadCountAsync()
    {
        return await _notificationRepository.GetUnReadCountAsync(CurrentUser.GetId());
    }

    public async Task<bool> PostMarkAsReadAsync(Guid id)
    {
        var notification = await _notificationRepository.FindAsync(id);

        if (!notification.IdentityUserId.HasValue)
            return true;

        if (notification.IdentityUserId != CurrentUser.Id)
            throw new UserFriendlyException(L["NotFound"]);

        notification.IsRead = true;
        await _notificationRepository.UpdateAsync(notification);

        return true;
    }

    public async Task<bool> PostMarkAllAsReadAsync()
    {
        var notifications = await _notificationRepository.GetListAsync(x => x.IdentityUserId == CurrentUser.Id && !x.IsRead);

        notifications.ForEach(x => x.IsRead = true);

        await _notificationRepository.UpdateManyAsync(notifications);

        return true;
    }

    #region Device Token

    [Authorize]
    public async Task<bool> SaveTokenAsync(string token)
    {
        Guid identityUserId = CurrentUser.GetId();

        var device = await _userDeviceRepository.FindAsync(x => x.Token == token);
        if (device == null)
        {
            await _userDeviceRepository.InsertAsync(new() { Token = token, IdentityUserId = identityUserId });
        }
        else if (device.IdentityUserId != identityUserId)
        {
            device.IdentityUserId = identityUserId;
            await _userDeviceRepository.UpdateAsync(device);
        }

        return true;
    }

    [AllowAnonymous]
    public async Task<bool> DeleteTokenAsync(string token)
    {
        await _userDeviceRepository.DeleteAsync(x => x.Token == token);

        return true;
    }

    #endregion Device Token
}
