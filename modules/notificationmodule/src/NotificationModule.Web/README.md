# How To use the AttachmentModule?

After adding the `AttachmentModule` to your solution and let your Modules deppends on it,

* Following these steps to add dynamic fields to your `Create/Update page`:
	1. must be registerd in your `Application.Contracts` module, in the `ConfigureServices` method:
	```csharp
		Configure<NotificationTypeOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new NotificationTypeDefinition(
                    name: OrderNotificationType.OrderCreated,
                    localizationKey: "NotificationType.OrderCreated",
                    order: 2,
                    layout: "Abp.StandardEmailTemplates.Layout",//StandardEmailTemplates.Layout,
                    localizationResource: typeof(AttachmentModuleResource),
                    virtualFilePath: $"/Notifications/TextTemplates/{OrderNotificationType.OrderCreated}.tpl",
                    multiTenancySides: MultiTenancySides.Host,
                    defaultAllowedChannels:
                    [
                        NotificationChannel.Push,
                    ]));
        });
	```
    3. add the template file to your project, under the path `virtualFilePath: ` you alreay configured above
    4. add following to your `.csproj` file to make sure the template file will be copied to the output folder:
	```csharp
        <ItemGroup>
		    <None Remove="Notifications\TextTemplates\*.tpl" />
		    <EmbeddedResource Include="Notifications\TextTemplates\*.tpl" />
	    </ItemGroup>
	```
    5. add `"notifications"` to the `Hangfire:Queues` array in your `appsettings.json` file.
    6. implement `ISmsProvider` interface for new Sms Provider like following in your `Domain` project
	```csharp
        public class MySmsProvider : ISmsProvider, ITransientDependency
        {
            public string Name => "MySms";

            public async Task SendAsync(SmsMessage smsMessage)
            {
                // code omitted for brevity
            }
        }
	```
    7. Send your Notification as following
	```csharp
        using (CultureHelper.Use(await _settingManager.GetOrNullForUserAsync(BaseModuleSettings.UserDeviceLanguage, userId: args.IdentityUserId)))
        {
            await _distributedEventBus.PublishAsync(new SendNotificationEto(
                tenantId: args.TenantId,
                identityUserId: args.IdentityUserId, // it is nullable, keep it null to send to all users
                title: L["Attachments of type '{0}' have been processed successfully", L[entityLocalizationKey]],
                body: null,
                notificationType: AttachmentNotificationType.AttachmentProcessFiles,
                entityId: args.AttachmentOwner,
                properties: idsHasErrors.IsEmpty ? [] : new() { { L["Errors"], string.Join(Environment.NewLine, idsHasErrors) } }
            ));
        }
	```

## Limitations
* Currently, the notification of null identityUserId will be skipped by SMS and Email providers, and only will be handled by Push provider

## How to Improve this Module:
* Look at //TODO: comments and handle them
