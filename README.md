# Medo

A .NET 11 application built on the [ABP Framework](ABP-README.md), designed as a **modular monolith** with **multi-tenancy** support and a dedicated database for each tenant.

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
 
> ⚠️ **You must start these containers before running the application.** The app will fail to start or connect without them.
 
Check that the containers are running with `docker ps` before launching the app.

## Architecture

![Medo Architecture](architecture.svg)

Medo is a **modular monolith**: a single deployable application split into well-isolated modules (see [Modules](#modules)) that share a common foundation. The **host** and **every tenant** each have **two dedicated PostgreSQL databases**: a **main database** for business data and a separate **audit log database** for audit logs. The **Outbox and Inbox** tables live only in the **Host main database**, which handles outbox/inbox processing for both the host and all tenants. Infrastructure concerns (cache, locks, messaging, background jobs) are provided by shared services.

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
| Logging & Traces | Serilog.Sinks.Seq | real-time search and analysis server for structured application logs, traces and metrics |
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

- **No lost events:** events are persisted durably before publishing, so a crash or broker outage cannot drop them.
- **Idempotent handlers:** the Inbox guards against duplicate delivery (at-least-once becomes effectively-once processing).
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

## Modules

| Module | Description |
|--------|-------------|
| [Base Module](#base-module) | Shared classes and common infrastructure that all other modules depend on |
| [Attachment Module](#attachment-module) | File upload, validation, processing, storage, Cloudflare CDN synchronization |
| [Entity Dynamic Field Module](#entity-dynamic-field-module) | Configurable dynamic fields for any entity, without schema changes |
| [Notification Module](#notification-module) | Multi-channel notifications (Push, SMS, Email) |

> 💡 **Using the modules without an ABP Commercial license:** All of these modules can be installed in any ABP application, regardless of your ABP license. Simply replace the **Pro / Commercial** packages with their **standard (open-source)** equivalents.

---

### Base Module

The foundation of the solution. It contains the shared classes, abstractions, and common infrastructure used across the codebase.

> ⚠️ **All other modules depend on the Base Module.** It must be installed and referenced whenever you use any of the other modules.

---

### Attachment Module

A reusable module for uploading, validating, processing, and storing file attachments in ABP-based applications.

**Key features**
- Form-ready file uploader component
- Per-type configuration (allowed extensions, size limits, etc.)
- Background processing, including compression and watermarking
- Optional Cloudflare CDN synchronization

📄 [Documentation](modules/attachmentmodule/README.md)

---

### Entity Dynamic Field Module

Adds configurable dynamic fields to any entity's form without requiring database schema changes. All dynamic field values are persisted in the entity's `ExtraProperties` column.

📄 [Documentation](modules/entitydynamicfieldmodule/README.md)

---

### Notification Module

Provides a unified API for sending notifications across multiple channels: **Push**, **SMS**, and **Email**. Each notification type is configured independently, with its own template, localization, and permitted channels.

📄 [Documentation](modules/notificationmodule/README.md)

---

## Featurees Overview:

![Medo Featurees](features.png)

> 💡 **Above image shows the Create Book modal, which shows:**
- **1. the Multi-Lingual feature that allows you to store your Entity's property in system languages (ex: English, Arabic, ...)**
- **2. the Attachment feature that allows you to upload any file typ and link it to your entity with 3 lines of code, as well as you can configure it to compress, add watermark and sync it with CDN**
- **3. the Entity Dynamic Field feature that allows you to store your Entity's property in system languages (ex: English, Arabic, ...)**

### Multi-Lingual feature
- Inherit IMultiLingualObject<> interface in your Entity to implement Multi-Lingual feature
```csharp
public class Book : AuditedAggregateRoot<Guid>, IMultiLingualObject<BookTranslation>
{
}
```
- then add the Mapping object like following to the Mapper class, so the when you map the Entity to the Dto, the property will be set as your current language:
```csharp
public override void AfterMap(Book source, BookDto destination)
{
    destination.Name = source.GetTranslatedProp(nameof(Book.Name), CultureInfo.CurrentCulture.Name);
}
```

- Multi-Lingual properties are stored as an array in jsonb column type in DB
![Multi-Lingual](multi-lingual-feature.png)

### Attachment feature
- Attachment feature that allows you to upload any file typ and link it to your entity with 3 lines of code, as well as you can configure it to compress, add watermark and sync it with CDN
```csharp
<fine-uploader asp-for="Book.ProductPhotoUuid" ownerId="@Book.AttachmentOwner" attachmentOwner="@BookAttachmentOwner.BookImage" />
```
![Attachment Uploader](modules/attachmentmodule/attachment-watermark.png)
> 💡 **Above image shows the uploaded image that applied watermark at the Top-Left side as configured in the settings**

### Entity Dynamic Field feature
- Entity Dynamic Field properties are stored in the ExtraProperties column in DB
![Entity Dynamic Field feature](modules/entitydynamicfieldmodule/entity-dynamic-field-feature.png)

### Notification feature
- Send notification with one line of code and will be displayed under the bill icon
![Notification feature](modules/notificationmodule/notification-bill.png)
