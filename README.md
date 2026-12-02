# Medo

A .NET 11 application built on the [ABP Framework](ABP-README.md), designed as a **modular monolith** with **multi-tenancy** support and a dedicated database for each tenant.

## Modules

| Module | Description |
|--------|-------------|
| [Attachment Module](#attachment-module) | File upload, validation, processing, storage, Cloudflare CDN synchronization |
| [Entity Dynamic Field Module](#entity-dynamic-field-module) | Configurable dynamic fields for any entity, without schema changes |
| [Notification Module](#notification-module) | Multi-channel notifications (Push, SMS, Email) |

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