# How To Install and Use The AttachmentModule?

After adding the `AttachmentModule` to your solution and let your Modules deppends on it,

* Follow these steps to add File uploader to your form:
	1. must be registerd in your `Application.Contracts` module, in the `ConfigureServices` method:
	```csharp
		Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: ProductAttachmentOwner.ProductPhoto,
                    localizationKey: "AttachmentOwner.ProductPhoto",
                    order: 3,
                    storeOnHost: false, //ex: Tenant image is  `storeOnHost: true`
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
    2. `@addTagHelper *, BaseModule.Web` must be added to the `_ViewImports.cshtml`, so `<fine-uploader ` TagHelper is defined now and can be used in your form.
    3. Configure the `BlobStoringOptions` in your `ConfigureServices` method of your `Domain` project, for example:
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

                container.UseDatabase(); //FirebaseCredential file is stored in DB for more security
            });
        });
	```
    4. use the uploader in your form:
	```csharp
        <div class=" mb-3">
            <fine-uploader asp-for="@Model[i].ProductPhotoUuid" ownerId="@Model[i].AttachmentOwner" attachmentOwner="@ProductAttachmentOwner.ProductPhoto" />
            <span asp-validation-for="@Model[i].ProductPhotoUuid" class="text-danger"></span>
        </div>
	```
    4. add `"attachments"` to the `Hangfire:Queues` array in your `appsettings.json` file.
    
## How to Improve this Module:
* Look at //TODO: comments and handle them
* you can Add a new option to add a file by URL instead of uploading it.
* Look at SizeLimit property in the BaseAttachmentsSettingsDto, it has an attribute of [Range(1, 30000000)],
it is a big limitation for the file size, and to be able to increas it, we must implement a `batch upload` on both front and backend and handle it.
* `Important` Handle adding attachments on create page, means when the `ownerId` still Not known
* Add a new Feature named `AttachmentModule` to be able to enable/disable the module for each tenant, 
and if it is disabled for a tenant, let workers skip handling for that tenant.
* Replace the FineUploader with Uppy https://uppy.io/examples/, configure upload using [ My Device, Link, OneDrive, Google Drive, ....]
Remove Fine Controller and relay on the File Controller only.