using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Hangfire;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NotificationModule.UserDevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;

namespace NotificationModule.Firebase;

[Queue("notifications")]
public class SendFireBaseBackgroundJob : AsyncBackgroundJob<SendFireBaseBackgroundJobArgs>, ITransientDependency
{
    private readonly ICurrentTenant _currentTenant;
    protected IUserDeviceRepository _userDeviceRepository;
    private readonly IFirebaseManager _firebaseManager;

    public SendFireBaseBackgroundJob(
        ICurrentTenant currentTenant,
        IUserDeviceRepository userDeviceRepository,
        IFirebaseManager firebaseManager)
    {
        _currentTenant = currentTenant;
        _userDeviceRepository = userDeviceRepository;
        _firebaseManager = firebaseManager;
    }

    public override async Task ExecuteAsync(SendFireBaseBackgroundJobArgs args)
    {
        using var tenantDispose = _currentTenant.Change(args.Message.TenantId);

        try
        {
            var firebaseApp = await _firebaseManager.InitFirebaseAppInstanceAsync();

            // See documentation on defining a message payload.
            var notification = new FirebaseAdmin.Messaging.Notification()
            {
                Title = args.Message.Title,
                Body = args.Message.Body,
                //ImageUrl =
            };

            var data = new Dictionary<string, string>()
            {
                { "title", args.Message.Title },
                { "body", args.Message.Body },
                { "route", JsonConvert.SerializeObject(new { id = args.Message.EntityId }) },
            };

            (int successCount, int failureCount) = await DoAsync(0, firebaseApp, args, notification, data, 0, 0);

            Logger.LogInformation(nameof(SendFireBaseBackgroundJob) + " => \n Successfully messages count is: {0} \n Failure messages count is: {1}", successCount, failureCount);
        }
        catch (FirebaseException ex)
        {
            Logger.LogError(ex, nameof(SendFireBaseBackgroundJob) + " => Failed send message: {0}\n{1}", ex.ErrorCode.ToString(), ex.Message);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, nameof(SendFireBaseBackgroundJob) + " => Failed send message: \n{0}", ex.Message);
        }
    }

    private async Task<(int successCount, int failureCount)> DoAsync(int skipCount,
        FirebaseApp firebaseApp,
        SendFireBaseBackgroundJobArgs args,
        FirebaseAdmin.Messaging.Notification notification,
        Dictionary<string, string> data,
        int successCount, int failureCount)
    {
        List<UserDevice> userDevices = [];

        // Firebase allows up to 500 targets per multicast request.
        var users_maxResultCount = 500;

        if (args.Message.IdentityUserId.HasValue)
            userDevices = await _userDeviceRepository.GetListAsync(x => x.IdentityUserId == args.Message.IdentityUserId.Value);
        else
            userDevices = await _userDeviceRepository.GetPagedListAsync(
                skipCount: skipCount,
                maxResultCount: users_maxResultCount,
                sorting: nameof(UserDevice.CreationTime),
                cancellationToken: default);

        var totalCount = userDevices.Count;
        var hasMore = totalCount == users_maxResultCount;
        if (totalCount > 0)
        {
            //Send a message to the devices by tokens.
            var response = await FirebaseMessaging.GetMessaging(firebaseApp).SendEachForMulticastAsync(
                new MulticastMessage()
                {
                    Fids = [.. userDevices.Select(x => x.Token)],
                    Notification = notification,
                    Data = data,
                });

            foreach (var (userDevice, sendResponse) in userDevices.Zip(response.Responses, (t, r) => (t, r)))
            {
                if (!sendResponse.IsSuccess)
                {
                    var errorCode = sendResponse.Exception?.MessagingErrorCode;
                    if (errorCode == MessagingErrorCode.Unregistered || errorCode == MessagingErrorCode.InvalidArgument)
                        await _userDeviceRepository.DeleteAsync(x => x.Token == userDevice.Token);
                }
            }

            successCount += response.SuccessCount;
            failureCount += response.FailureCount;
        }

        if (!args.Message.IdentityUserId.HasValue && hasMore)
            return await DoAsync(skipCount + users_maxResultCount, firebaseApp, args, notification, data, successCount, failureCount);

        return (successCount, failureCount);
    }
}