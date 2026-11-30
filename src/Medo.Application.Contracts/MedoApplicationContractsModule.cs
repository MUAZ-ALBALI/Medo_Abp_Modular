using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using NotificationModule;
using Volo.Abp.Account;
using Volo.Abp.AuditLogging;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Gdpr;
using Volo.Abp.Identity;
using Volo.Abp.LanguageManagement;
using Volo.Abp.Modularity;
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
    //Custom Added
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
}
