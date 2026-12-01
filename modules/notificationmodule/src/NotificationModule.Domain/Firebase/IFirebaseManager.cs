using FirebaseAdmin;
using FirebaseAdmin.Auth;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace NotificationModule.Firebase;

public interface IFirebaseManager : ITransientDependency
{
    Task<FirebaseApp> InitFirebaseAppInstanceAsync();

    Task<UserRecord> GetFirebaseUserAsync(string uid, string idToken);

    Task SendAsync(FirebaseMessage message);

    Task SendAsync(FirebaseMessage message, string topic);
}
