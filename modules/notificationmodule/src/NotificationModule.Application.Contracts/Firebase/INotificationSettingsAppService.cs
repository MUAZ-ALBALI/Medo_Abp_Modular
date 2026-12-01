using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace NotificationModule.Firebase;

public interface IFirebaseSettingsAppService : IApplicationService
{
    Task<FirebaseSettingsDto> GetAsync();

    Task UpdateAsync(FirebaseSettingsDto input);

    Task<FirebaseScriptSettingDto> GetConfigAsync();
}
