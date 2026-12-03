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
    typeof(MedoDomainModule),
    typeof(MedoApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpAccountPublicApplicationModule),
    typeof(AbpAccountAdminApplicationModule),
    typeof(SaasHostApplicationModule),
    typeof(ChatApplicationModule),
    typeof(AbpAuditLoggingApplicationModule),
    typeof(TextTemplateManagementApplicationModule),
    typeof(AbpOpenIddictProApplicationModule),
    typeof(LanguageManagementApplicationModule),
    typeof(FileManagementApplicationModule),
    typeof(AbpGdprApplicationModule),
    typeof(CmsKitProApplicationModule),
    typeof(AIManagementApplicationModule),
    typeof(AIManagementClientApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    //Custom For Medo
    typeof(NotificationModuleApplicationModule),
    typeof(EntityDynamicFieldModuleApplicationModule),
    typeof(BaseModuleApplicationModule),
    typeof(AttachmentModuleApplicationModule)
    )]
public class MedoApplicationModule : AbpModule
{

}
