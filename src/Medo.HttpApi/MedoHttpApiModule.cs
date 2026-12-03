using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using Localization.Resources.AbpUi;
using Medo.Localization;
using NotificationModule;
using Volo.Abp.Account;
using Volo.Abp.AuditLogging;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Gdpr;
using Volo.Abp.Identity;
using Volo.Abp.LanguageManagement;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict;
using Volo.Abp.PermissionManagement.HttpApi;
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
   typeof(MedoApplicationContractsModule),
   typeof(AbpPermissionManagementHttpApiModule),
   typeof(AbpSettingManagementHttpApiModule),
   typeof(AbpIdentityHttpApiModule),
   typeof(AbpAccountAdminHttpApiModule),
   typeof(TextTemplateManagementHttpApiModule),
   typeof(AbpAuditLoggingHttpApiModule),
   typeof(AbpOpenIddictProHttpApiModule),
   typeof(LanguageManagementHttpApiModule),
   typeof(FileManagementHttpApiModule),
   typeof(SaasHostHttpApiModule),
   typeof(AbpGdprHttpApiModule),
   typeof(CmsKitProHttpApiModule),
   typeof(ChatHttpApiModule),
   typeof(AIManagementHttpApiModule),
   typeof(AIManagementClientHttpApiModule),
   typeof(AbpAccountPublicHttpApiModule),
   typeof(AbpFeatureManagementHttpApiModule),
   //Custom For Medo
   typeof(NotificationModuleHttpApiModule),
   typeof(EntityDynamicFieldModuleHttpApiModule),
   typeof(BaseModuleHttpApiModule),
   typeof(AttachmentModuleHttpApiModule)
   )]
public class MedoHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<MedoResource>()
                .AddBaseTypes(
                    typeof(AbpUiResource)
                );
        });
    }
}
