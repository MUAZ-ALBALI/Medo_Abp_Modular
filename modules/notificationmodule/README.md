# Notification Module

The Notification Module provides a shared notification pipeline for ABP applications. Producers publish a notification event; the module stores the notification and dispatches it through the channels enabled for its type. The current providers support an in-app notification center, Firebase push, queued email, and SMS through a host-supplied gateway provider.

## Contents

- [At a glance](#at-a-glance)
- [Architecture](#architecture)
- [Design and channel behavior](#design-and-channel-behavior)
- [Integration guide](#integration-guide)
- [Email templates](#email-templates)
- [Firebase push setup](#firebase-push-setup)
- [SMS provider setup](#sms-provider-setup)
- [Background processing](#background-processing)
- [Operational and security considerations](#operational-and-security-considerations)
- [Screenshots](#screenshots)
- [Roadmap](#roadmap)

## At a glance

| Concern | Module approach |
|---|---|
| Producer integration | Publish `SendNotificationEto` through ABP's distributed event bus |
| Persistence | Store tenant-aware notification records with read state and arbitrary string properties |
| Channel dispatch | Resolve registered `INotificationProvider`s and check the per-type/per-channel setting |
| In-app UX | Notification bell, unread count, and mark-as-read operations |
| Email | Scriban template per notification type, sent through ABP's `IEmailSender` |
| Push | Firebase Cloud Messaging, queued for registered user devices |
| SMS | Persisted SMS attempts and a pluggable `ISmsProvider` implementation |

> **Scope:** The module provides the dispatch pipeline and channel integrations. The host application supplies notification types and localized content, configures its email service, and implements an SMS gateway provider if SMS is required.

## Architecture

The host publishes one event for a notification. The module persists it, then dispatches to each enabled channel. Firebase sends, SMS retries, and recurring cleanup use the `notifications` Hangfire queue.

![Notification Module architecture](notification-module-architecture.svg)

### Module layers

The module follows ABP's layered module structure:

| Layer | Responsibility |
|---|---|
| `Domain.Shared` | Notification event/type contracts, settings names, localization, Firebase and SMS models |
| `Domain` | Notification aggregate/manager, channel providers, email-template registration, SMS provider contracts |
| `Application.Contracts` | App-service contracts, DTOs, permissions, and Firebase attachment-owner registration |
| `Application` | Notification and SMS app services, Firebase jobs, event handlers, and recurring workers |
| `EntityFrameworkCore` | Notification, user-device, and SMS persistence and repositories |
| `HttpApi` / `HttpApi.Client` | Notification and settings API exposure and client integration |
| `Web` | Notification widget, Firebase client integration, settings pages, SMS page, and navigation |

## Design and channel behavior

### Event-driven, type-based dispatch

`SendNotificationEto` carries the tenant ID, optional recipient user ID, title, body, notification type, entity ID, and a string-to-string properties dictionary. A distributed event handler creates a `Notification` record and passes it to `NotificationManager`.

The manager checks the setting for each registered channel and notification type before invoking its provider. `NotificationTypeOptions` defines a notification type's name, localization key, order, email layout/template path, tenancy sides, and default enabled channels. The defaults initialize the settings UI; administrators can then enable or disable channels per type.

### Channel behavior

| Channel | Current behavior |
|---|---|
| **In-app** | Notification records are visible in the notification center. Authenticated users can view their own notifications and broadcast records, see unread counts, and mark records as read. |
| **Push** | Firebase sends title/body and an entity-ID route to registered devices. Targeting a specific user sends to that user's devices; a null user ID targets registered devices in the event's tenant. |
| **Email** | Sends only when a recipient user ID is supplied. The title is the subject; the type-specific Scriban template receives title, body, and properties. Delivery uses the host's ABP `IEmailSender`. |
| **SMS** | Sends only when a recipient user ID and phone number are available. The current notification provider queues the notification title as the SMS text; a host-supplied `ISmsProvider` sends it through the configured gateway. |

The notification record is persisted independently of whether a channel is enabled or an external provider succeeds. `Properties` are stored with the record and supplied to the email template; the current Firebase payload contains title, body, and entity ID, not arbitrary properties.

### Tenant-aware persistence and user devices

Notifications, registered Firebase device IDs, and SMS records are stored in the module's EF Core model and are tenant-aware. User IDs are indexed rather than enforced through an Identity foreign key, keeping the module decoupled from a particular Identity DbContext.

SMS records track `Pending`, `Sent`, or `Failed` status, attempt count, and provider error messages. Notification records include creation time, read state, type, entity ID, and properties.

### Administration and permissions

The Web layer contributes notification, Firebase, and SMS groups to **Administration → Settings**. The module defines separate permissions for notification-channel settings, Firebase settings, SMS settings, and the SMS administration page. Grant only the permissions required by each operational role.

## Integration guide

Add only the module layers used by the host. A server-rendered application typically uses the Web layer; a service-only host can omit it.

### 1. Add project references and ABP module dependencies

Reference the module project from the matching host layer and add its ABP module to that layer's `[DependsOn]` declaration:

| Host layer | Module project | ABP module |
|---|---|---|
| Domain shared | `NotificationModule.Domain.Shared` | `NotificationModuleDomainSharedModule` |
| Domain | `NotificationModule.Domain` | `NotificationModuleDomainModule` |
| Application contracts | `NotificationModule.Application.Contracts` | `NotificationModuleApplicationContractsModule` |
| Application | `NotificationModule.Application` | `NotificationModuleApplicationModule` |
| Entity Framework Core | `NotificationModule.EntityFrameworkCore` | `NotificationModuleEntityFrameworkCoreModule` |
| HTTP API | `NotificationModule.HttpApi` | `NotificationModuleHttpApiModule` |
| HTTP API client | `NotificationModule.HttpApi.Client` | `NotificationModuleHttpApiClientModule` |
| Web | `NotificationModule.Web` | `NotificationModuleWebModule` |

For example, add the matching project reference (adjust the relative path for your project):

```xml
<ItemGroup>
  <ProjectReference Include="..\..\modules\notificationmodule\src\NotificationModule.Application.Contracts\NotificationModule.Application.Contracts.csproj" />
</ItemGroup>
```

Then add the corresponding module dependency while preserving the host module's existing dependencies:

```csharp
[DependsOn(
    typeof(NotificationModuleApplicationContractsModule)
    // Keep the host module's other dependencies here.
)]
public class MyApplicationContractsModule : AbpModule
{
}
```

### 2. Include the EF Core model and apply migrations

The module provides `NotificationModuleDbContext`. If the host combines module entities in a shared DbContext, include the module model configuration in `OnModelCreating`:

```csharp
builder.ConfigureNotificationModule();
```

Include the module's `Notification`, `UserDevice`, and `Sms` tables and indexes in the host's migrations.

### 3. Register a notification type

Register notification types in the host's **Domain module**, alongside the domain-level options and template resources. Use the host's localization resource rather than the Notification Module's resource.

```csharp
using BaseModule.Notifications;
using MyProject.Localization;
using Volo.Abp.Emailing.Templates;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;

public static class OrderNotificationType
{
    public const string OrderCreated = "OrderCreated";
}

public class MyDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<NotificationTypeOptions>(options =>
        {
            options.AddOrUpdateDefinition(new NotificationTypeDefinition(
                name: OrderNotificationType.OrderCreated,
                localizationKey: "NotificationType.OrderCreated",
                order: 2,
                layout: StandardEmailTemplates.Layout,
                localizationResource: typeof(MyProjectResource),
                virtualFilePath: "/Notifications/TextTemplates/OrderCreated.tpl",
                multiTenancySides: MultiTenancySides.Both,
                defaultAllowedChannels:
                [
                    NotificationChannel.Push,
                    NotificationChannel.Email,
                ]));
        });
    }
}
```

Use the host's actual permission, localization resource, and tenancy model. `defaultAllowedChannels` sets the initial per-type channel settings; it does not prevent an administrator from changing those settings.

### 4. Publish a notification

Publish `SendNotificationEto` from an application service, domain event handler, or background job. Supply the correct tenant and recipient IDs and localize the title/body before publishing when recipient-specific language is required.

```csharp
using BaseModule.Notifications;
using System.Collections.Generic;

await _distributedEventBus.PublishAsync(new SendNotificationEto(
    tenantId: CurrentTenant.Id,
    identityUserId: recipientUserId,
    title: L["Notification.OrderCreated"].Value,
    body: L["Notification.OrderCreated.Body"].Value,
    notificationType: OrderNotificationType.OrderCreated,
    entityId: order.Id.ToString(),
    properties: new Dictionary<string, string>
    {
        ["orderNumber"] = order.Number
    }));
```

`identityUserId` may be `null` to create a broadcast notification. With the current providers, broadcasts are sent to push devices only; the SMS and email providers skip notifications without a specific user. The in-app notification center can display broadcast records to users in the event's tenant.

### 5. Add the email template to the virtual file system

The `virtualFilePath` in the notification definition must resolve to an embedded Scriban `.tpl` file. The module's built-in templates are embedded in `Domain.Shared`; add host templates to an embedded host assembly and register that assembly with ABP's virtual file system.

For example, add `Notifications\TextTemplates\OrderCreated.tpl` to the host's Domain.Shared project:

```scriban
<h2>{{ model.title }}</h2>
<p>{{ model.body }}</p>
<p>Order: {{ model.properties.orderNumber }}</p>
```

Embed the template in the project:

```xml
<ItemGroup>
  <None Remove="Notifications\TextTemplates\*.tpl" />
  <EmbeddedResource Include="Notifications\TextTemplates\*.tpl" />
</ItemGroup>
```

Ensure the host's Domain.Shared module adds its assembly to `AbpVirtualFileSystemOptions` with `AddEmbedded<...>()`. The module defines a Scriban template named `NotificationType.{NotificationType}` for each registered notification type. The configured layout and localization resource are applied when rendering.

### 6. Enable the Hangfire queue

Firebase delivery, failed-SMS retries, and notification cleanup use the `notifications` Hangfire queue. Ensure the Hangfire server polls it:

```json
{
  "Hangfire": {
    "Queues": [ "default", "notifications" ]
  }
}
```

Keep existing queues and append `notifications`. Without a worker polling this queue, queued Firebase sends and recurring background work will not run.

> Enable or disable channels for each notification type: Navigate to **Administration → Settings → Notification Settings**.

## Email templates

Email dispatch uses the notification type to resolve `NotificationType.{Name}` and renders it with Scriban. The template model contains `title`, `body`, and `properties`; the notification title is also used as the email subject. Configure the host's ABP email sender separately.

The notification type's `localizationResource` is used for inline template localization. Localize the title/body in the producer before publishing if they need to match a recipient's language; distributed event handling does not infer a different language for each recipient.

## Firebase push setup

Push delivery requires both the notification channel to be enabled for the type and Firebase to be enabled in the host/tenant Firebase settings. Configure the Firebase web application fields and VAPID key, upload the Firebase service-account JSON in **Firebase Settings**, and enable Firebase.

The credential upload uses the module's `FirebaseCredential` attachment owner and Blob Storing. Include and configure the Attachment Module's upload/API and storage infrastructure if it is not already part of the host.

The Web module adds the Firebase script to the application layout. In supported browsers it requests notification permission, registers for Firebase messaging, and saves the authenticated user's Firebase Installation ID through the notification app service. Push recipients must have a registered device ID. Invalid or unregistered device IDs are removed when Firebase reports them.

> Enable or disable push notifications through Firebase: Navigate to **Administration → Settings → Firebase Settings**.

## SMS provider setup

The Notification Module defines `ISmsProvider` but does not include a concrete third-party SMS gateway. Implement and register a provider in the host:

> Enable or disable SMS notifications: Navigate to **Administration → Settings → Notification Settings**, Set your provider keys, Set `IsEnable = true`.

```csharp
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Sms;

public interface IHostSmsGateway
{
    Task SendAsync(SmsMessage smsMessage);
}

public sealed class ContosoSmsProvider : ISmsProvider, ITransientDependency
{
    public string Name => "Contoso";
    private readonly IHostSmsGateway _gateway;

    public ContosoSmsProvider(IHostSmsGateway gateway) => _gateway = gateway;

    public Task SendAsync(SmsMessage smsMessage) =>
        _gateway.SendAsync(smsMessage);
}
```

Replace the placeholder with the gateway integration. The **SMS Settings** page lists registered provider names; select one, configure its credentials, set the retry limit, and enable SMS. A provider exception marks the SMS record as failed and stores the error for the retry worker.

## Background processing

The Application module registers two recurring Hangfire workers:

- **SMS retry:** checks host and active tenant data every five minutes and retries failed SMS records up to the configured maximum attempt count.
- **Notification cleanup:** runs daily and removes notification records older than one month.

Firebase sends are enqueued as background jobs. The `notifications` queue must be actively processed for these jobs and recurring workers to make progress.

## Operational and security considerations

- **Channel gates:** A channel must be enabled for the notification type. Firebase and SMS also have their own enabled/provider settings.
- **Recipient semantics:** Set `tenantId` explicitly. A null `identityUserId` broadcasts only to push devices for that tenant; SMS and email require a recipient user.
- **SMS data:** SMS records contain phone numbers, message text, attempt counts, and error details. Apply the host's data-access and retention policies to these records.
- **Firebase credentials:** Treat the uploaded service-account JSON and provider credentials as secrets. Restrict Firebase/SMS settings permissions to trusted administrators.
- **Email delivery:** Configure the host's `IEmailSender` and verify the configured template path, layout, and localization resource.
- **Push prerequisites:** A client must grant browser notification permission and register its Firebase Installation ID before it can receive push messages.
- **Queue operations:** Monitor the `notifications` Hangfire queue and failed background jobs; a correctly configured notification event does not imply successful external delivery.

## Screenshots

**In-app notification center**

![In-app notification center](notification-bill.png)

**Per-type channel settings**

![Notification channel settings](notification-settings.png)

**Firebase web configuration and service-account upload**

![Firebase settings](notification-firebase-settings.png)

**SMS provider and retry settings**

![SMS settings](notification-sms-settings.png)

**Cloudflare settings page from the host application**

![Cloudflare settings](notification-cloudflare-settings.png)

## Roadmap

- Review the `//TODO:` comments in the codebase and address them.