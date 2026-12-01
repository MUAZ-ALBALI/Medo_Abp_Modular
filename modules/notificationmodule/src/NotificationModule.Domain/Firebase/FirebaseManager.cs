using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Localization;
using NotificationModule.Localization;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.BlobStoring;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Settings;

namespace NotificationModule.Firebase;

public class FirebaseManager : IFirebaseManager
{
    private readonly IStringLocalizer<NotificationModuleResource> L;
    private readonly IBackgroundJobManager _backgroundJobManager;
    private readonly ISettingProvider _settingProvider;
    private readonly ICurrentTenant _currentTenant;
    private readonly IBlobContainerFactory _blobContainerFactory;

    public FirebaseManager(IStringLocalizer<NotificationModuleResource> l,
        IBackgroundJobManager backgroundJobManager,
        ISettingProvider settingProvider,
        ICurrentTenant currentTenant,
        IBlobContainerFactory blobContainerFactory)
    {
        L = l;
        _backgroundJobManager = backgroundJobManager;
        _settingProvider = settingProvider;
        _currentTenant = currentTenant;
        _blobContainerFactory = blobContainerFactory;
    }

    public virtual async Task<FirebaseApp> InitFirebaseAppInstanceAsync()
    {
        //https://firebase.google.com/docs/admin/setup#initialize-sdk 
        //upload Firebase Credential json file in the Firebase settings page

        var appName = _currentTenant.Id?.ToString() ?? "Host";

        var existingApp = FirebaseApp.GetInstance(appName);
        if (existingApp != null)
            return existingApp;

        //we are deleting the existing app instance when the file is updated, so we can safely create a new instance here
        var blobContainer = _blobContainerFactory.Create(FirebaseAttachmentOwner.FirebaseCredential);
        var credentialFileBlobId = await _settingProvider.GetOrNullAsync(name: FirebaseSettings.Setting.CredentialFileBlobId);
        if (credentialFileBlobId.IsNullOrWhiteSpace() || !await blobContainer.ExistsAsync(credentialFileBlobId))
            throw new UserFriendlyException("Firebase credential file not found. upload it via the Firebase settings page in the admin panel.");

        return FirebaseApp.Create(new AppOptions()
        {
            Credential = (await CredentialFactory.FromStreamAsync<ServiceAccountCredential>(await blobContainer.GetOrNullAsync(credentialFileBlobId), default)).ToGoogleCredential()
        }, appName);
    }

    public virtual async Task<UserRecord> GetFirebaseUserAsync(string uid, string idToken)
    {
        var firebaseApp = await InitFirebaseAppInstanceAsync();

        FirebaseToken decodedToken = await FirebaseAuth.GetAuth(firebaseApp).VerifyIdTokenAsync(idToken);
        if (uid != decodedToken.Uid)
            throw new UserFriendlyException(L["Your Token Not Verified!"],
                code: "FirebaseManager_TokenNotVerified");

        var firebaseUser = await FirebaseAuth.GetAuth(firebaseApp).GetUserAsync(uid);

        if (firebaseUser.Email.IsNullOrWhiteSpace())
            throw new UserFriendlyException(L["Your {0} account does not provide your Email!", firebaseUser.ProviderData?.FirstOrDefault()?.ProviderId],
                code: "FirebaseManager_NoEmailProvided");

        return firebaseUser;
    }

    public virtual async Task SendAsync(FirebaseMessage message) =>
        await SendMessageAsync(message, null);

    public virtual async Task SendAsync(FirebaseMessage message, string topic) =>
        await SendMessageAsync(message, topic);

    protected virtual async Task SendMessageAsync(FirebaseMessage message, string topic)
    {
        if (!await _settingProvider.IsTrueAsync(FirebaseSettings.Setting.IsEnabled))
            return;

        await _backgroundJobManager.EnqueueAsync(new SendFireBaseBackgroundJobArgs
        {
            Message = message,
            Topic = message.IdentityUserId.HasValue ? null : topic,
        });
    }
}