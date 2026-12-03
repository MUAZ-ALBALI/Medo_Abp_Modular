using AttachmentModule;
using BaseModule;
using BaseModule.Attachments;
using EntityDynamicFieldModule;
using EntityDynamicFieldModule.EntityDynamicFields;
using Medo.DefaultAttachmentTypes;
using Medo.EntityDynamicFields;
using Medo.Permissions;
using NotificationModule;
using Volo.Abp.Account;
using Volo.Abp.AuditLogging;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Gdpr;
using Volo.Abp.Identity;
using Volo.Abp.LanguageManagement;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TextTemplateManagement;
using Volo.AIManagement;
using Volo.AIManagement.Client;
using Volo.Chat;
using Volo.CmsKit;
using Volo.FileManagement;
using Volo.Saas.Host;

namespace Medo;

[DependsOn(
    typeof(MedoDomainSharedModule),
    typeof(AbpFeatureManagementApplicationContractsModule),
    typeof(AbpSettingManagementApplicationContractsModule),
    typeof(AbpIdentityApplicationContractsModule),
    typeof(AbpAccountPublicApplicationContractsModule),
    typeof(AbpAccountAdminApplicationContractsModule),
    typeof(SaasHostApplicationContractsModule),
    typeof(AbpAuditLoggingApplicationContractsModule),
    typeof(AbpOpenIddictProApplicationContractsModule),
    typeof(TextTemplateManagementApplicationContractsModule),
    typeof(LanguageManagementApplicationContractsModule),
    typeof(FileManagementApplicationContractsModule),
    typeof(AbpGdprApplicationContractsModule),
    typeof(ChatApplicationContractsModule),
    typeof(CmsKitProApplicationContractsModule),
    typeof(AIManagementApplicationContractsModule),
    typeof(AIManagementClientApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationContractsModule),
    //Custom For Medo
    typeof(NotificationModuleApplicationContractsModule),
    typeof(EntityDynamicFieldModuleApplicationContractsModule),
    typeof(BaseModuleApplicationContractsModule),
    typeof(AttachmentModuleApplicationContractsModule)
)]
public class MedoApplicationContractsModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        MedoDtoExtensions.Configure();
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<EntityDynamicFieldOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new EntityDynamicFieldDefinition(
                    name: DefaultEntityDynamicField.Book,
                    localizationKey: DefaultEntityDynamicField.Book,
                    multiTenancySides: MultiTenancySides.Both,
                    order: 1
                ));
        });

        Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: DefaultAttachmentType.BookImage,
                    localizationKey: "AttachmentOwner." + DefaultAttachmentType.BookImage,
                    order: 4,
                    storeOnHost: false,
                    acceptFiles: "",
                    allowedExtensions: ".png,.jpg,.jpeg",
                    itemLimit: 1,
                    sizeLimit: 1024000,
                    getPolicies:
                    [
                        MedoPermissions.Books.Default,
                    ],
                    createPolicies:
                    [
                        MedoPermissions.Books.Create,
                    ],
                    updatePolicies:
                    [
                        MedoPermissions.Books.Edit,
                    ],
                    deletePolicies:
                    [
                        MedoPermissions.Books.Delete,
                    ]));
        });
    }
}
