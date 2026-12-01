using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace NotificationModule.Sms;

public interface ISmsAppService : IApplicationService
{
    Task<PagedResultDto<SmsDto>> GetListAsync(GetSmsFilterListDto input);
}