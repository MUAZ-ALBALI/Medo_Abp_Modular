using AttachmentModule.Attachments;
using AttachmentModule.Permissions;
using BaseModule;
using BaseModule.Attachments;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace AttachmentModule;

[DependsOn(
    typeof(BaseModuleApplicationContractsModule),
    typeof(AttachmentModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class AttachmentModuleApplicationContractsModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: DefaultAttachmentOwner.Watermark,
                    localizationKey: "AttachmentOwner.Watermark",
                    order: 1,
                    storeOnHost: false,
                    acceptFiles: "",
                    allowedExtensions: ".png,.jpg,.jpeg",
                    itemLimit: 1,
                    sizeLimit: 1024000,
                    createPolicies:
                    [
                        AttachmentModulePermissions.Settings,
                    ],
                    updatePolicies:
                    [
                        AttachmentModulePermissions.Settings,
                    ],
                    deletePolicies:
                    [
                        AttachmentModulePermissions.Settings,
                    ]));
        });
    }
}
