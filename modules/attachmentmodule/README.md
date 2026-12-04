# AttachmentModule: Installation and Usage Guide

A reusable module for uploading, validating, processing, and storing file attachments in ABP-based applications. It provides a form-ready file uploader, per-type configuration, background processing (compression, watermarking), and optional Cloudflare CDN synchronization.

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Installation and Setup](#installation-and-setup)
  - [1. Add module references](#add-module-references)
  - [2. Register Attachment Types](#register-attachment-types)
  - [3. Enable the Tag Helper](#enable-the-tag-helper)
  - [4. Configure Blob Storage](#configure-blob-storage)
  - [5. Add the Uploader to Your Form](#add-the-uploader-to-your-form)
  - [6. Register the Hangfire Queue](#register-the-hangfire-queue)
  - [7. Review Module Settings](#review-module-settings)
- [Configuration Reference](#configuration-reference)
- [Cloudflare Synchronization](#cloudflare-synchronization)
- [Roadmap and Improvements](#roadmap-and-improvements)

## Overview 

![Attachment Uploader](attachment-watermark.png)
> 💡 **Above image shows the uploaded image that applied watermark at the Top-Left side as configured in the settings**

- Attachment settings
![Attachment settings](attachment-settings.png)

## Prerequisites

Add the `AttachmentModule` to your solution.

## Installation and Setup

### 1. Add Module References

Each layer of your project must reference the matching layer of the `AttachmentModule` and declare the dependency on it. Add a `ProjectReference` in the `.csproj` file and a `[DependsOn]` attribute on the module class of each layer:

| Your project | Reference | `[DependsOn]` |
|---|---|---|
| `Domain` | `AttachmentModule.Domain` | `typeof(AttachmentDomainModule)` |
| `Application` | `AttachmentModule.Application` | `typeof(AttachmentApplicationModule)` |
| `Web` | `AttachmentModule.Web` | `typeof(AttachmentWebModule)` |
| `other layers` | `AttachmentModule.*` | `typeof(Attachment*Module)` |

Only add the layers your project actually uses. Domain references Domain, Application references Application, and so on. Never reference a different layer.

**1. Add the `ProjectReference`** (example for the `Domain` project):

```xml
<ItemGroup>
    <ProjectReference Include="../../modules/attachmentmodule/src/AttachmentModule.Domain/AttachmentModule.Domain.csproj" />
</ItemGroup>
```

**2. Add `[DependsOn]` to the module class** (example for the `Domain` project):

```csharp
[DependsOn(
    typeof(AttachmentModuleDomainModule)
    // ...your other module dependencies
)]
public class MyProjectDomainModule : AbpModule
{
}
```

> **Note:** Adjust the paths and module class names to match your solution structure. Keep your existing `[DependsOn]` entries and only append the new one.

### 2. Register Attachment Types

In your `Application.Contracts` module, register each attachment type in the `ConfigureServices` method:

```csharp
Configure<AttachmentOptions>(options =>
{
    options.AddOrUpdateDefinition(
        new AttachmentTypeDefinition(
            name: ProductAttachmentOwner.ProductPhoto,
            localizationKey: "AttachmentOwner.ProductPhoto",
            order: 3,
            storeOnHost: false, // e.g. a Tenant image uses `storeOnHost: true`
            acceptFiles: "",
            allowedExtensions: ".png,.jpg,.jpeg",
            itemLimit: 1,
            sizeLimit: 1024000,
            createPolicies:
            [
                ProductPermissions.Create,
            ],
            updatePolicies:
            [
                ProductPermissions.Update,
            ],
            deletePolicies:
            [
                ProductPermissions.Delete,
            ]));
});
```

### 3. Enable the Tag Helper

Add the following line to `_ViewImports.cshtml` so the `<fine-uploader>` tag helper is available in your views:

```cshtml
@addTagHelper *, BaseModule.Web
```

### 4. Configure Blob Storage

In the `ConfigureServices` method of your `Domain` project, configure `AbpBlobStoringOptions`:

```csharp
Configure<AbpBlobStoringOptions>(options =>
{
    options.Containers.ConfigureDefault(container =>
    {
        container.IsMultiTenant = MultiTenancyConsts.IsEnabled;

        container.UseFileSystem(fileSystem =>
        {
            fileSystem.BasePath = configuration["BlobStoringOptions:FileSystem:BasePath"];
        });
    });

    options.Containers.Configure(FirebaseAttachmentOwner.FirebaseCredential, container =>
    {
        container.IsMultiTenant = MultiTenancyConsts.IsEnabled;

        // The Firebase credential file is stored in the database for added security.
        container.UseDatabase();
    });
});
```

### 5. Add the Uploader to Your Form

```cshtml
<div class="mb-3">
    <fine-uploader asp-for="@Model[i].ProductPhotoUuid"
                   ownerId="@Model[i].AttachmentOwner"
                   attachmentOwner="@ProductAttachmentOwner.ProductPhoto" />
    <span asp-validation-for="@Model[i].ProductPhotoUuid" class="text-danger"></span>
</div>
```

### 6. Register the Hangfire Queue

Add `"attachments"` to the `Hangfire:Queues` array in `appsettings.json`:

```json
{
  "Hangfire": {
    "Queues": [ "default", "attachments" ]
  }
}
```

### 7. Review Module Settings

Run the application and navigate to **Administration → Settings → Attachments Settings** to adjust the settings to your needs.

## Configuration Reference

| Setting / Action | Description |
| --- | --- |
| **AllowWatermark** | Applies a watermark to uploaded files. Available only when the attachment type includes image extensions. |
| **Process Files** | Re-processes all existing files according to the current settings (compression, watermarking, etc.). |

## Cloudflare Synchronization

Use this to sync files of the `AttachmentType.Photo` type with Cloudflare.

1. Navigate to **Administration → Settings → Cloudflare Settings** and enter your keys.
2. An event handler uploads files to the CDN and removes them when the corresponding actions occur.
3. `SyncCloudflareWorker` detects files that have not been synced and processes them as needed. This is particularly useful for files added before the Cloudflare settings were configured.

## Roadmap and Improvements

**High priority**

- **Support attachments on create pages.** Handle uploads when the `ownerId` is not yet known.

**Planned enhancements**

- **Resolve open `//TODO:` comments** found throughout the codebase.
- **Upload by URL.** Add an option to attach a file from a URL instead of uploading it.
- **Increase the file size limit.** `SizeLimit` in `BaseAttachmentsSettingsDto` is currently restricted by `[Range(1, 30000000)]`. Raising it requires implementing batch (chunked) upload on both the front end and back end.
- **Tenant-level feature toggle.** Introduce an `AttachmentModule` feature to enable or disable the module per tenant, and have background workers skip tenants where it is disabled.
- **Replace FineUploader with [Uppy](https://uppy.io/examples/).** Support multiple sources (My Device, Link, OneDrive, Google Drive, and more), and remove the Fine controller so that only the File controller remains.