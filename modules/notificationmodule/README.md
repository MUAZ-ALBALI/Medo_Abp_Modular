# NotificationModule: Installation and Usage Guide

## Table of Contents

- [1. Overview](#overview)
- [2. Installation](#installation)
  - [2.1 Add Module References](#add-module-references)
  - [2.2 Register the Notification Type](#register-the-notification-type)
  - [2.3 Add the Template File](#add-the-template-file)
  - [2.4 Embed the Template in the Project](#embed-the-template-in-the-project)
  - [2.5 Configure the Hangfire Queue](#configure-the-hangfire-queue)
  - [2.6 Implement an SMS Provider](#implement-an-sms-provider)
- [3. Sending a Notification](#sending-a-notification)
- [4. Configuration](#configuration)
  - [4.1 Notification Settings](#notification-settings)
  - [4.2 Firebase Settings](#firebase-settings)
  - [4.3 SMS Settings](#sms-settings)
- [5. Limitations](#limitations)
- [6. Future Improvements](#future-improvements)

---

## 1. Overview

The `NotificationModule` provides a unified way to send notifications through multiple channels (Push, SMS, and Email). Each notification type can be configured independently, with its own template, localization, and allowed channels.

**Prerequisite:** The `NotificationModule` has been added to your solution.

- Notification bill
![Notification Bill](notification-bill.png)

- Notification settings
![Notification settings](notification-settings.png)

- Notification Cloudflare CDN settings
![Notification Cloudflare settings](notification-cloudflare-settings.png)

- Notification Sms settings
![Notification Sms settings](notification-sms-settings.png)

- Notification Firebase settings
![Notification Firebase settings](notification-firebase-settings.png)

---

## 2. Installation

### 2.1 Add Module References

Each layer of your project must reference the matching layer of the `NotificationModule` and declare the dependency on it. Add a `ProjectReference` in the `.csproj` file and a `[DependsOn]` attribute on the module class of each layer:

| Your project | Reference | `[DependsOn]` |
|---|---|---|
| `Domain` | `NotificationModule.Domain` | `typeof(NotificationDomainModule)` |
| `Application` | `NotificationModule.Application` | `typeof(NotificationApplicationModule)` |
| `Web` | `NotificationModule.Web` | `typeof(NotificationWebModule)` |
| `other layers` | `NotificationModule.*` | `typeof(Notification*Module)` |

Only add the layers your project actually uses. Domain references Domain, Application references Application, and so on. Never reference a different layer.

**1. Add the `ProjectReference`** (example for the `Domain` project):

```xml
<ItemGroup>
    <ProjectReference Include="../../modules/notificationmodule/src/NotificationModule.Domain/NotificationModule.Domain.csproj" />
</ItemGroup>
```

**2. Add `[DependsOn]` to the module class** (example for the `Domain` project):

```csharp
[DependsOn(
    typeof(NotificationDomainModule)
    // ...your other module dependencies
)]
public class MyProjectDomainModule : AbpModule
{
}
```

> **Note:** Adjust the paths and module class names to match your solution structure. Keep your existing `[DependsOn]` entries and only append the new one.

### 2.2 Register the Notification Type

In your `Application.Contracts` module, register the notification type inside the `ConfigureServices` method:

```csharp
Configure<NotificationTypeOptions>(options =>
{
    options.AddOrUpdateDefinition(
        new NotificationTypeDefinition(
            name: OrderNotificationType.OrderCreated,
            localizationKey: "NotificationType.OrderCreated",
            order: 2,
            layout: "Abp.StandardEmailTemplates.Layout", // StandardEmailTemplates.Layout
            localizationResource: typeof(AttachmentModuleResource),
            virtualFilePath: $"/Notifications/TextTemplates/{OrderNotificationType.OrderCreated}.tpl",
            multiTenancySides: MultiTenancySides.Host,
            defaultAllowedChannels:
            [
                NotificationChannel.Push,
            ]));
});
```

| Parameter | Description |
|---|---|
| `name` | Unique name of the notification type. |
| `localizationKey` | Localization key used to display the notification type name. |
| `order` | Display order of the notification type. |
| `layout` | Template layout used when rendering the notification. |
| `localizationResource` | Resource type that contains the localization entries. |
| `virtualFilePath` | Path of the template file (see [2.3 Add the Template File](#add-the-template-file)). |
| `multiTenancySides` | Defines which side (Host, Tenant, or Both) the notification applies to. |
| `defaultAllowedChannels` | Channels enabled by default for this notification type. |

### 2.3 Add the Template File

Add the template file to your project at the path configured in `virtualFilePath` in the previous step.

### 2.4 Embed the Template in the Project

Add the following to your `.csproj` file so the template file is embedded and included in the build output:

```xml
<ItemGroup>
    <None Remove="Notifications\TextTemplates\*.tpl" />
    <EmbeddedResource Include="Notifications\TextTemplates\*.tpl" />
</ItemGroup>
```

### 2.5 Configure the Hangfire Queue

Add `"notifications"` to the `Hangfire:Queues` array in your `appsettings.json` file:

```json
{
  "Hangfire": {
    "Queues": [ "default", "notifications" ]
  }
}
```

> **Note:** Keep your existing queues in the array and only append `"notifications"`.

### 2.6 Implement an SMS Provider

To add a new SMS provider, implement the `ISmsProvider` interface in your `Domain` project:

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

---

## 3. Sending a Notification

Publish a `SendNotificationEto` event through the distributed event bus. Wrap the call in `CultureHelper.Use(...)` so the notification is localized to the recipient's device language.

```csharp
using (CultureHelper.Use(await _settingManager.GetOrNullForUserAsync(
    BaseModuleSettings.UserDeviceLanguage, userId: args.IdentityUserId)))
{
    await _distributedEventBus.PublishAsync(new SendNotificationEto(
        tenantId: args.TenantId,
        identityUserId: args.IdentityUserId, // nullable; keep null to send to all users
        title: L["Attachments of type '{0}' have been processed successfully", L[entityLocalizationKey]],
        body: null,
        notificationType: AttachmentNotificationType.AttachmentProcessFiles,
        entityId: args.AttachmentOwner,
        properties: idsHasErrors.IsEmpty
            ? []
            : new() { { L["Errors"], string.Join(Environment.NewLine, idsHasErrors) } }
    ));
}
```

---

## 4. Configuration

### 4.1 Notification Settings

Enable or disable channels for each notification type:

1. Navigate to **Administration → Settings → Notification Settings**.

### 4.2 Firebase Settings

Enable or disable push notifications through Firebase:

1. Navigate to **Administration → Settings → Firebase Settings**.

### 4.3 SMS Settings

Enable or disable SMS notifications:

1. Navigate to **Administration → Settings → Notification Settings**.
2. Set your provider keys.
3. Set `IsEnable = true`.

---

## 5. Limitations

- Notifications with a `null` `identityUserId` (sent to all users) are skipped by the SMS and Email providers. Only the Push provider handles them.

---

## 6. Future Improvements

- Review the `//TODO:` comments in the codebase and address them.