using BaseModule;
using BaseModule.Attachments;
using NotificationModule.Firebase;
using NotificationModule.Permissions;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace NotificationModule;

[DependsOn(
    typeof(BaseModuleApplicationContractsModule),
    typeof(NotificationModuleDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class NotificationModuleApplicationContractsModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: FirebaseAttachmentOwner.FirebaseCredential,
                    localizationKey: "AttachmentOwner.FirebaseCredential",
                    order: 2,
                    storeOnHost: false,
                    acceptFiles: "",
                    allowedExtensions: ".json",
                    itemLimit: 1,
                    sizeLimit: 1024000,
                    getPolicies:
                    [
                        NotificationModulePermissions.FirebaseSettings,
                    ],
                    createPolicies:
                    [
                        NotificationModulePermissions.FirebaseSettings,
                    ],
                    updatePolicies:
                    [
                        NotificationModulePermissions.FirebaseSettings,
                    ],
                    deletePolicies:
                    [
                        NotificationModulePermissions.FirebaseSettings,
                    ]));
        });
    }
}
