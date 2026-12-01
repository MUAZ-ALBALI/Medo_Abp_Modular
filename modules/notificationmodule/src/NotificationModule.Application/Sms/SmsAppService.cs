using Microsoft.AspNetCore.Authorization;
using NotificationModule.Permissions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace NotificationModule.Sms;

[Authorize(NotificationModulePermissions.Sms)]
public class SmsAppService : NotificationModuleAppService, ISmsAppService
{
    private readonly ISmsRepository _smsRepository;
    public SmsAppService(ISmsRepository smsRepository)
    {
        _smsRepository = smsRepository;
    }

    public virtual async Task<PagedResultDto<SmsDto>> GetListAsync(GetSmsFilterListDto input)
    {
        var (items, count) = await _smsRepository.GetListAsync(input.Filter, input.Status, null, input.Sorting, input.MaxResultCount, input.SkipCount);

        return new PagedResultDto<SmsDto>
        {
            TotalCount = count,
            Items = ObjectMapper.Map<List<Sms>, List<SmsDto>>(items)
        };
    }
}