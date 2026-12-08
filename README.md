# Medo

A .NET 11 application built on the [ABP Framework](ABP-README.md), designed as a **modular monolith** with **multi-tenancy** support. Its reusable ABP modules separate shared platform capabilities from application-specific business logic, while the host and each tenant receive dedicated databases.

## Prerequisites

This is an **ABP Commercial** application. Before running it, add your ABP license code to the `appsettings.secrets.json` files:

```json
{
  "AbpLicenseCode": "<YOUR_ABP_LICENSE_CODE>"
}
```

> ⚠️ `appsettings.secrets.json` contains sensitive data. Make sure it is excluded from source control (e.g. listed in `.gitignore`) and never commit your license code.

## Running the Infrastructure (Docker)
 
The Docker setups for the required infrastructure are stored in the **`etc/docker`** folder:
 
| Service | Purpose |
|---------|---------|
| **RabbitMQ** | Message queue / event bus |
| **Redis** | Distributed cache and distributed locks |
| **PostgreSQL with pgvector** | Database server (host and tenant databases) |
| **Seq** | Structured log server |
 
> ⚠️ **You must start these containers before running the application.** The app will fail to start or connect without them.
 
Check that the containers are running with `docker ps` before launching the app.

## Architecture

![Medo Architecture](architecture.svg)

Medo is a **modular monolith**: a single deployable application split into well-isolated modules (see [Reusable Modules](#reusable-modules)) that share a common foundation. The **host** and **every tenant** each have **two dedicated PostgreSQL databases**: a **main database** for business data and a separate **audit log database** for audit logs. The **Outbox and Inbox** tables live only in the **Host main database**, which handles outbox/inbox processing for both the host and all tenants. Infrastructure concerns (cache, locks, messaging, background jobs) are provided by shared services.

## Tech Stack

| Area | Technology | Purpose |
|------|------------|---------|
| Framework | .NET 11 · ABP Framework (Commercial) | Application framework, modularity, multi-tenancy |
| Database | PostgreSQL via `EntityFrameworkCore.PostgreSql` | Main + audit log database for the host and for each tenant |
| Caching | Redis | Distributed cache shared across application instances |
| Messaging | RabbitMQ | Message queue / distributed event bus between services |
| Reliability | Outbox / Inbox pattern | Reliable and idempotent event-driven communication (stored in the Host main DB) |
| Background processing | Hangfire | Background jobs, scheduled and recurring workers |
| Distributed locking | `DistributedLock.Redis` | Mutual exclusion across multiple instances |
| Authentication | OpenIddict | OAuth 2.0 / OpenID Connect server |
| Health monitoring | `AspNetCore.HealthChecks` | Liveness/readiness checks for the app and its dependencies |
| Profiling | MiniProfiler | Request and SQL performance profiling |
| Logging | Serilog + Seq | Structured application logs with centralized search and analysis |
| Object mapping | Mapperly | Compile-time (source-generated) object mapping |
| Export | MiniExcel | Low-memory Excel export |
| Frontend | ASP.NET Core MVC & Razor Pages, jQuery, Bootstrap | Server-rendered UI |

### Databases (PostgreSQL)

The host and every tenant each get **two databases**:

| Database | Content |
|----------|---------|
| Main database | Business data (for the host: tenants, configuration, and the **Outbox / Inbox** tables) |
| Audit log database | Audit logs, stored separately from business data |

So a solution with *N* tenants has *2 × (N + 1)* databases. Keeping audit logs in their own database isolates the high write volume of auditing from the main workload, allows independent backup, retention and scaling policies for audit data, and strengthens data isolation.

> The Outbox and Inbox tables exist **only in the Host main database**. Tenant databases do not contain them.

### Caching (Redis)

Redis is used as the distributed cache so every application instance sees the same cached data. This reduces database load and keeps response times low, which is especially valuable in a multi-tenant setup where many tenants share the same host.

### Messaging (RabbitMQ)

RabbitMQ acts as the message queue and distributed event bus. Modules and services publish events and consume them asynchronously, which decouples producers from consumers and lets work be buffered and processed at its own pace.

### Outbox / Inbox Pattern

Events are not sent to the broker directly from business code. Instead:

- **Outbox:** outgoing events are first saved in the Outbox table, then published to RabbitMQ by a background process.
- **Inbox:** incoming events are recorded in the Inbox table before being handled, so a message that is delivered more than once is processed only once.

**Where it is stored:** the Outbox and Inbox tables live **only in the Host main database**. A single outbox/inbox mechanism handles events for **both the host and all tenants**, so there is one place to publish from, monitor, and retry, and tenant databases stay free of messaging infrastructure.

**Benefits for event-driven design**

- **Durable publishing:** events are persisted before publishing, allowing pending messages to be retried after application or broker interruptions.
- **Duplicate protection:** the Inbox records received messages so duplicate deliveries can be identified and handled safely.
- **Resilience:** if RabbitMQ is temporarily unavailable, events wait in the Outbox and are delivered once it recovers.
- **Centralized processing:** one outbox/inbox pipeline serves the host and every tenant.
- **Better decoupling and scalability:** request handling stays fast because publishing happens in the background.

### Background Jobs and Workers (Hangfire)

Hangfire runs long-running, deferred, and recurring work outside the request pipeline. In Medo this includes tasks such as attachment processing (compression, watermarking, CDN synchronization) and notification delivery. Jobs are persistent and retried automatically on failure.

### Distributed Lock (DistributedLock.Redis)

When several application instances run at once, `DistributedLock.Redis` makes sure that critical sections, such as recurring jobs or outbox publishing, are executed by only one instance at a time.

### Health Checks (AspNetCore.HealthChecks)

Health check endpoints report the status of the application and its dependencies (PostgreSQL, Redis, RabbitMQ), making it easy to plug into load balancers, orchestrators, and monitoring tools.

### Profiling (MiniProfiler)

MiniProfiler shows per-request timings and executed SQL queries during development, helping to find slow endpoints and N+1 query problems early.

### Mapping and Export (Mapperly, MiniExcel)

- **Mapperly** generates mapping code at compile time, so there is no reflection overhead and mapping errors surface at build time.
- **MiniExcel** exports large datasets to Excel with low memory consumption.

### Authentication (OpenIddict)

OpenIddict provides the OAuth 2.0 / OpenID Connect server used for authentication and token issuing.

### Frontend

The UI is server-rendered using **ASP.NET Core MVC** and **Razor Pages**, with **jQuery** for client-side behavior and **Bootstrap** for layout and styling.

## Custom Code Changes

Medo customizes and extends the default ABP template. To see which code changes were made, or which changes you must add when integrating the modules into your own application, search the whole solution for:

```
//Custom For Medo
```

Every customization is marked with this comment, so a global search (e.g. `Ctrl+Shift+F` in Visual Studio / Rider / VS Code) will list all of them.

## Reusable Modules

The solution is organized around a shared foundation and three feature modules. Each feature module follows ABP's layered architecture and can be integrated selectively; see its guide for project dependencies, configuration, and host responsibilities.

| Module | Strengths |
|--------|-----------|
| [Base Module](#base-module) | Shared contracts, settings, localization, lookup and helper utilities, and common attachment/notification abstractions used by the feature modules |
| [Attachment Module](#attachment-module) | Owner-defined upload policies, separate metadata and blob storage, reusable uploader, background image processing, and optional Cloudflare Images synchronization |
| [Entity Dynamic Field Module](#entity-dynamic-field-module) | Admin-managed fields without adding business-table columns; validated values live in the host entity's `ExtraProperties`, with localized forms and extensible field types |
| [Notification Module](#notification-module) | Type-based event dispatch to in-app, Firebase push, email, and pluggable SMS channels, with per-type settings and tenant-aware records |

> **ABP edition note:** This solution currently targets ABP Commercial and includes Commercial package dependencies. Reusing the custom modules with ABP Community may be possible, but requires replacing or removing commercial dependencies and adapting any commercial-only integrations; the modules are not license-free drop-ins as currently configured.

---

### Base Module

The foundation of the solution. It centralizes shared contracts, settings, localization, lookup DTOs, and common helpers. It also exposes the attachment and notification abstractions consumed by the feature modules, helping keep their contracts consistent across application layers.

> ⚠️ **All other modules depend on the Base Module.** It must be installed and referenced whenever you use any of the other modules.

---

### Attachment Module

A reusable attachment lifecycle for ABP applications. The host defines attachment owners and their policies; the module validates uploads, stores file content through ABP Blob Storing, and tracks metadata separately.

**Key features**
- Owner-specific file types, extensions, size/item limits, tenancy behavior, and authorization policies
- Reusable FineUploader-based Razor Tag Helper and upload/download application services
- Optional image compression and watermarking, including background reprocessing
- Optional Cloudflare Images synchronization for photo attachments
- Attachment metadata and file content stored separately, with host-selected blob storage

📄 [Documentation](modules/attachmentmodule/README.md)

---

### Entity Dynamic Field Module

Adds configurable, localized fields to supported entity forms without requiring a new database column per field. Administrators manage field definitions separately; the host validates submitted values and stores them in the entity's `ExtraProperties`.

**Key features**
- Reusable form component with built-in and provider-extensible field types
- Server-side validation against current field definitions and type-specific rules
- Tenant-aware definitions and settings, with metadata caching and invalidation
- Translated field names, help text, and option labels

📄 [Documentation](modules/entitydynamicfieldmodule/README.md)

---

### Notification Module

Provides an event-driven notification pipeline that persists notification records and dispatches through enabled channels.

**Key features**
- In-app notification center with unread counts and read-state management
- Firebase push delivery to registered devices, including tenant-scoped broadcasts
- Per-type Scriban email templates using the host's ABP email sender
- Pluggable SMS gateway integration with persisted attempt status and retry processing
- Per-notification-type channel settings and tenant-aware records

📄 [Documentation](modules/notificationmodule/README.md)

---

## Feature Overview

![Medo feature overview](features.png)

> The screenshot shows the Create Book form and illustrates how the solution's reusable capabilities can be composed in a business workflow:
> - **Multilingual values:** store translated entity properties for the application's supported languages.
> - **Attachments:** upload files under owner-specific rules, with optional image processing and CDN synchronization.
> - **Dynamic fields:** add configurable fields without changing the business entity's database schema.

### Multilingual data

Implement `IMultiLingualObject<TTranslation>` on an entity to store translated values:
```csharp
public class Book : AuditedAggregateRoot<Guid>, IMultiLingualObject<BookTranslation>
{
}
```

Map the translated property to the current culture in the entity-to-DTO mapper:
```csharp
public override void AfterMap(Book source, BookDto destination)
{
    destination.Name = source.GetTranslatedProp(nameof(Book.Name), CultureInfo.CurrentCulture.Name);
}
```

Translated properties are stored as an array in a PostgreSQL `jsonb` column.

![Multilingual data example](multi-lingual-feature.png)

### Attachment workflow

Use the module's Tag Helper on a host form and configure the attachment owner in the application:
```csharp
<fine-uploader asp-for="Book.ProductPhotoUuid" ownerId="@Book.AttachmentOwner" attachmentOwner="@BookAttachmentOwner.BookImage" />
```

![Attachment watermark example](modules/attachmentmodule/attachment-watermark.png)

> The example image shows a configured watermark applied to an uploaded image.

### Dynamic fields

Dynamic field definitions are managed independently of business entities. The host validates submitted values and stores them in the entity's `ExtraProperties`.

![Entity Dynamic Field example](modules/entitydynamicfieldmodule/entity-dynamic-field-feature.png)

### Notifications

Publish a `SendNotificationEto` through ABP's distributed event bus; the module persists it and dispatches to channels enabled for its notification type. Email and SMS require a user recipient; push can also target tenant-scoped broadcasts.

![Notification center example](modules/notificationmodule/notification-bill.png)
