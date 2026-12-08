# Attachment Module

The Attachment Module provides a reusable, policy-aware file attachment service for ABP applications. It separates file metadata from file content, supports per-owner upload rules and storage configuration, and integrates with a FineUploader-based Razor Tag Helper. For images, it can also compress and watermark files, process existing files in the background, and optionally synchronize photos with Cloudflare Images.

## Contents

- [At a glance](#at-a-glance)
- [Architecture](#architecture)
- [Design and capabilities](#design-and-capabilities)
- [Integration guide](#integration-guide)
- [Settings and file processing](#settings-and-file-processing)
- [Optional Cloudflare integration](#optional-cloudflare-integration)
- [Operational and security considerations](#operational-and-security-considerations)
- [Screenshots](#screenshots)
- [Roadmap](#roadmap)

## At a glance

| Concern | Module approach |
|---|---|
| File metadata | Audited, tenant-aware `Attachment` records in the module's EF Core table |
| File content | ABP Blob Storing, using a container selected by attachment owner |
| Upload policy | Per-owner limits, file extensions, tenancy behavior, and operation policies |
| Form integration | Reusable `<fine-uploader>` Razor Tag Helper from `BaseModule.Web` |
| Image processing | Optional photo compression and watermarking, including reprocessing existing files |
| Background processing | Hangfire queue for attachment processing and scheduled Cloudflare synchronization |
| Cloud delivery | Optional Cloudflare Images integration for photo attachments |

> **Scope:** The module manages attachment metadata, blob content, and upload lifecycle. The host application defines attachment owners, associates them with persisted business records, and selects the blob-storage provider.

## Architecture

An attachment owner is the integration boundary between the host application and this module. The host registers the owner and its policies; the module validates uploads, stores the file in the owner's blob container, and records the metadata needed to retrieve or process it.

![Attachment Module architecture](attachment-module-architecture.svg)

### Module layers

The module follows ABP's layered module structure:

| Layer | Responsibility |
|---|---|
| `Domain.Shared` | Attachment DTOs shared across layers, file categories, settings names, localization, and error codes |
| `Domain` | Attachment entity, owner definitions/settings, blob operations, processing rules, and repository contract |
| `Application.Contracts` | Attachment, settings, and Cloudflare app-service contracts and permissions |
| `Application` | Upload/read/delete services, event handlers, background processing job, and Cloudflare sync worker |
| `EntityFrameworkCore` | Attachment DbContext/model configuration and cached repository |
| `HttpApi` / `HttpApi.Client` | File upload/download endpoints and client integration |
| `Web` | FineUploader assets, Tag Helper integration, settings pages, and navigation |

## Design and capabilities

### Metadata and file content have separate responsibilities

The `Attachment` entity stores ownership and file metadata: tenant, `AttachmentOwner`, `OwnerId`, blob ID, name, extension, content type, size, processing status, and optional CDN path. The file bytes are stored through ABP Blob Storing rather than in the metadata row.

The blob container is selected using the attachment owner's name. This lets the host configure a default storage provider or specialize storage for a specific owner. The `StoreOnHost` setting controls whether the module operates in the host or current-tenant context for that owner.

### Attachment owners define policy and limits

Each `AttachmentTypeDefinition` declares a unique owner name, localization key, order, host-storage behavior, accepted file types/extensions, item and size limits, and optional get/create/update/delete policies. An optional `IAttachmentSettingProvider` can resolve limits dynamically for a particular owner and request parameter.

At upload time, the module checks the owner policy and validates the owner ID, file extension, per-owner item limit, and configured size limit before storing the blob and inserting metadata.

### Image processing is reusable and reprocessable

Files are classified by extension as `Photo`, `PDF`, `Video`, `Audio`, or `Document`. Photo attachments can be compressed and watermarked according to owner settings. Watermark images can be configured per owner, with a default watermark available as a fallback.

The **Process Files** action queues existing files for processing with the current settings; it does not require each file to be uploaded again. Processing is performed in the background and reports completion through the module's notification integration.

### Events keep related systems in sync

Attachment metadata changes invalidate attachment caches. Distributed entity events allow the module to upload newly created/reprocessed photos to Cloudflare and to clean up blobs/CDN copies when an attachment is deleted and its blob is no longer referenced by another attachment.

## Integration guide

Add only the module layers used by the host. The module's Web layer depends on its HTTP API and application contracts; a headless client does not need the Web layer.

### 1. Add project references and ABP module dependencies

Reference the module project from the matching host layer and add its ABP module to that layer's `[DependsOn]` declaration:

| Host layer | Module project | ABP module |
|---|---|---|
| Domain shared | `AttachmentModule.Domain.Shared` | `AttachmentModuleDomainSharedModule` |
| Domain | `AttachmentModule.Domain` | `AttachmentModuleDomainModule` |
| Application contracts | `AttachmentModule.Application.Contracts` | `AttachmentModuleApplicationContractsModule` |
| Application | `AttachmentModule.Application` | `AttachmentModuleApplicationModule` |
| Entity Framework Core | `AttachmentModule.EntityFrameworkCore` | `AttachmentModuleEntityFrameworkCoreModule` |
| HTTP API | `AttachmentModule.HttpApi` | `AttachmentModuleHttpApiModule` |
| HTTP API client | `AttachmentModule.HttpApi.Client` | `AttachmentModuleHttpApiClientModule` |
| Web | `AttachmentModule.Web` | `AttachmentModuleWebModule` |

For example, add the matching project reference (adjust the relative path for your project):

```xml
<ItemGroup>
  <ProjectReference Include="..\..\modules\attachmentmodule\src\AttachmentModule.Application.Contracts\AttachmentModule.Application.Contracts.csproj" />
</ItemGroup>
```

Then add the corresponding module dependency while preserving the host module's existing dependencies:

```csharp
[DependsOn(
    typeof(AttachmentModuleApplicationContractsModule)
    // Keep the host module's other dependencies here.
)]
public class MyApplicationContractsModule : AbpModule
{
}
```

### 2. Register an attachment owner

Register attachment owners in the host's application-contracts module using `AttachmentOptions`. Keep the owner name stable: it is used as the attachment identifier, storage container name, and configuration key.

```csharp
using BaseModule.Attachments;

public static class ProductAttachmentOwner
{
    public const string ProductPhoto = "ProductPhoto";
}

public class MyApplicationContractsModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(new AttachmentTypeDefinition(
                name: ProductAttachmentOwner.ProductPhoto,
                localizationKey: "AttachmentOwner.ProductPhoto",
                order: 1,
                storeOnHost: false,
                acceptFiles: "image/*",
                allowedExtensions: ".png,.jpg,.jpeg",
                itemLimit: 1,
                sizeLimit: 1024000,
                getPolicies: [ProductPermissions.Default],
                createPolicies: [ProductPermissions.Create],
                updatePolicies: [ProductPermissions.Edit],
                deletePolicies: [ProductPermissions.Delete]));
        });
    }
}
```

Use the host application's real permission names and define them in its permission system. `allowedExtensions` is a comma-separated list with a leading dot for each extension. `acceptFiles` is the browser input hint; server-side validation uses the configured extension and size limits.

### 3. Configure Blob Storing

Configure an ABP Blob Storing provider in the host's Domain module. The attachment manager requests a blob container named after the `AttachmentOwner`; a default container configuration can serve all owners, while named configurations can override it.

```csharp
var configuration = context.Services.GetConfiguration();

Configure<AbpBlobStoringOptions>(options =>
{
    options.Containers.ConfigureDefault(container =>
    {
        // Keep this consistent with the application's tenancy model and owner StoreOnHost settings.
        container.IsMultiTenant = MultiTenancyConsts.IsEnabled;

        container.UseFileSystem(fileSystem =>
        {
            fileSystem.BasePath = configuration["BlobStoringOptions:FileSystem:BasePath"];
        });
    });
});
```

The example uses the File System provider; configure the corresponding provider module and path for your deployment. ABP Database, cloud, or other providers can be used instead. Configure named containers when an owner needs storage behavior different from the default.

### 4. Include the EF Core model and apply migrations

The module registers `AttachmentModuleDbContext`. If the host combines module entities in a shared DbContext, include the module model configuration in `OnModelCreating`:

```csharp
builder.ConfigureAttachmentModule();
```

Include the module table and indexes in the host's migrations. The blob provider stores file bytes separately; the EF Core migration stores attachment metadata.

### 5. Enable the uploader in Razor views

Import the Tag Helper in the relevant `_ViewImports.cshtml`:

```cshtml
@addTagHelper *, BaseModule.Web
```

Then add `<fine-uploader>` to the form. `ownerId` must identify an already-persisted business record; the current integration does not support uploading before the record has been saved.

```cshtml
<fine-uploader asp-for="ProductPhotoIds"
               ownerId="@Model.Id.ToString()"
               attachmentOwner="@ProductAttachmentOwner.ProductPhoto" />
<span asp-validation-for="ProductPhotoIds" class="text-danger"></span>
```

The Tag Helper checks the owner's create/delete policies when deciding which upload controls to render. The server-side service also evaluates configured policies for its supported operations; do not treat hidden UI controls as authorization.

### 6. Enable the Hangfire queue

Attachment reprocessing jobs and the scheduled Cloudflare worker use the `attachments` queue. Ensure the Hangfire server polls that queue:

```json
{
  "Hangfire": {
    "Queues": [ "default", "attachments" ]
  }
}
```

The application module registers `SyncCloudflareWorker` during application initialization. The worker's daily Cloudflare synchronization requires the queue to be processed even if manual file reprocessing is not used.

### 7. Configure permissions and settings

Grant the appropriate attachment owner policies to application users. Grant `AttachmentModule.Settings` to users who manage attachment processing settings and `AttachmentModule.CloudflareSettings` to users who manage CDN settings.

In the administration UI, open **Administration → Settings → Attachments Settings** to configure per-owner limits and image processing. Open **Cloudflare Settings** only when using the optional Cloudflare integration.

## Settings and file processing

| Setting | Purpose |
|---|---|
| `AcceptFiles` | Browser file-picker hint; does not replace server-side extension checks |
| `AllowedExtensions` | Comma-separated, dot-prefixed extensions allowed for the owner |
| `ItemLimit` | Maximum number of attachments for an owner ID |
| `SizeLimit` | Maximum size of each uploaded file in bytes |
| `CompressImage` | Compresses photo files during upload or queued reprocessing |
| `AllowWatermark` | Applies a configured watermark to photo files |
| Watermark position, size, opacity, and margins | Controls how the owner's or default watermark is applied |

The settings DTO currently limits `ItemLimit` to 1–1,000 and `SizeLimit` to 1–30,000,000 bytes. Uploads are not chunked, so coordinate this limit with the host's HTTP request-body limits.

The **Process Files** action queues files for an attachment owner using its current processing settings. The background job processes batches, uses a distributed lock to avoid overlapping work for the same owner/tenant, and publishes a completion notification.

## Optional Cloudflare integration

Cloudflare synchronization applies to attachments classified as `Photo`; other attachment categories remain in the configured blob storage. To enable it:

1. Open **Administration → Settings → Cloudflare Settings**.
2. Provide the Cloudflare account ID, account hash, and API token, then enable synchronization.
3. An event handler uploads files to the CDN and removes them when the corresponding actions occur.
4. `SyncCloudflareWorker` detects files that have not been synced and processes them as needed. This is particularly useful for files added before the Cloudflare settings were configured.


After creation or reprocessing, the event handler uploads eligible photos and records their CDN path. On deletion, it removes the CDN image when no other attachment metadata record references the same blob. The scheduled worker checks host and tenant data for photos that do not yet have a CDN path and attempts synchronization.

Treat the API token as a secret: grant Cloudflare settings permissions only to trusted administrators and use the application's approved secret-management process.

## Operational and security considerations

- **Persisted owner IDs:** Uploads require a non-empty, saved owner ID. On create screens, save the business entity first, then allow attachment upload.
- **Per-owner authorization:** Configure get/create/update/delete policies according to the host entity's access rules. The policy definition and the routes exposed by the host must agree.
- **Tenant boundaries:** `StoreOnHost` changes the tenant context used for an owner. Configure blob-container tenancy consistently, and verify host/tenant access expectations for each owner.
- **File limits:** Configure allowed extensions, per-file size, and per-owner item limits for each owner. The `acceptFiles` value only guides the browser picker.
- **Storage lifecycle:** Deleting an attachment removes its metadata; the event handler removes the underlying blob only when no other attachment refers to it.
- **Existing files:** Changes to compression/watermark settings do not automatically rewrite old files. Use **Process Files** to queue reprocessing.
- **HTTP exposure:** The module exposes file-serving routes as well as policy-checked application-service operations. Review route exposure and authorization in the host application before making attachment URLs public.

## Screenshots

**Uploaded photo with the configured watermark (applied watermark at the Top-Left side as configured in the settings)**

![Attachment uploader showing a watermarked photo](attachment-watermark.png)

**Per-owner upload limits, image processing, watermark, and reprocessing settings**

![Attachment settings](attachment-settings.png)

## Roadmap

- **Resolve open `//TODO:` comments** found throughout the codebase.
- Support uploads before a new business entity has been saved (create page) by adding a safe temporary-owner workflow.
- Support adding an attachment by entering a URL.
- **Increase the file size limit.** `SizeLimit` in `BaseAttachmentsSettingsDto` is currently restricted by `[Range(1, 30000000)]`. Raising it requires implementing batch (chunked) upload on both the front end and back end.
- **Tenant-level feature toggle.** Introduce an `AttachmentModule` feature to enable or disable the module per tenant, and have background workers skip tenants where it is disabled.
- **Replace FineUploader with [Uppy](https://uppy.io/examples/).** Support multiple sources (My Device, Link, OneDrive, Google Drive, and more), and remove the Fine controller so that only the File controller remains.