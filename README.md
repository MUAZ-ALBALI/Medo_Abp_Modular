# Medo 
* A .NET 11.0.0 application built with the ABP Framework using a Modular Monolith architecture, featuring multi-tenancy with an isolated database for each tenant. 
* Includes [Attachment Module](#attachmentmodule), [Notification Module](#notificationmodule), and [Entity Dynamic Field Module](#entitydynamicfieldmodule).

### [ABP Framework](ABP-README.md)


### 1. [Attachment Module](\modules\attachmentmodule\src\AttachmentModule.Web\README.md)
* A reusable module for uploading, validating, processing, and storing file attachments in ABP-based applications. It provides a form-ready file uploader, per-type configuration, background processing (compression, watermarking), and optional Cloudflare CDN synchronization.

### 2. [Entity Dynamic Field Module](\modules\entitydynamicfieldmodule\src\EntityDynamicFieldModule.Web\README.md)
* Lets you add configurable dynamic fields to any entity's form without changing its database schema. All dynamic field values are stored in the entity's `ExtraProperties` column.

### 3. [Notification Module](\modules\notificationmodule\src\NotificationModule.Web\README.md)
* Provides a unified way to send notifications through multiple channels (Push, SMS, and Email). Each notification type can be configured independently, with its own template, localization, and allowed channels.