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

📄 [Documentation](modules/attachmentmodule/src/AttachmentModule.Web/README.md)

---

### Entity Dynamic Field Module

Adds configurable dynamic fields to any entity's form without requiring database schema changes. All dynamic field values are persisted in the entity's `ExtraProperties` column.

📄 [Documentation](modules/entitydynamicfieldmodule/src/EntityDynamicFieldModule.Web/README.md)

---

### Notification Module

Provides a unified API for sending notifications across multiple channels: **Push**, **SMS**, and **Email**. Each notification type is configured independently, with its own template, localization, and permitted channels.

📄 [Documentation](modules/notificationmodule/src/NotificationModule.Web/README.md)