using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using Microsoft.Extensions.DependencyInjection;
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
using Volo.Abp.VirtualFileSystem;
using Volo.AIManagement;
using Volo.AIManagement.Client;
using Volo.Chat;
using Volo.CmsKit;
using Volo.FileManagement;
using Volo.Saas.Host;

namespace Medo;

[DependsOn(
    typeof(MedoApplicationContractsModule),
    typeof(AbpPermissionManagementHttpApiClientModule),
    typeof(AbpFeatureManagementHttpApiClientModule),
    typeof(AbpIdentityHttpApiClientModule),
    typeof(AbpAccountAdminHttpApiClientModule),
    typeof(AbpAccountPublicHttpApiClientModule),
    typeof(SaasHostHttpApiClientModule),
    typeof(AbpAuditLoggingHttpApiClientModule),
    typeof(AbpOpenIddictProHttpApiClientModule),
    typeof(TextTemplateManagementHttpApiClientModule),
    typeof(LanguageManagementHttpApiClientModule),
    typeof(FileManagementHttpApiClientModule),
    typeof(AbpGdprHttpApiClientModule),
    typeof(CmsKitProHttpApiClientModule),
    typeof(ChatHttpApiClientModule),
    typeof(AIManagementHttpApiClientModule),
    typeof(AIManagementClientHttpApiClientModule),
    typeof(AbpSettingManagementHttpApiClientModule),
    //Custom For Medo
    typeof(NotificationModuleHttpApiClientModule),
    typeof(EntityDynamicFieldModuleHttpApiClientModule),
    typeof(BaseModuleHttpApiClientModule),
    typeof(AttachmentModuleHttpApiClientModule)
)]
public class MedoHttpApiClientModule : AbpModule
{
    public const string RemoteServiceName = "Default";

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(MedoApplicationContractsModule).Assembly,
            RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<MedoHttpApiClientModule>();
        });
    }
}
