using AttachmentModule;
using BaseModule;
using EntityDynamicFieldModule;
using Medo.Localization;
using Medo.MultiTenancy;
using Microsoft.Extensions.DependencyInjection;
using NotificationModule;
using NotificationModule.Firebase;
using Volo.Abp.AuditLogging;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.Database;
using Volo.Abp.BlobStoring.FileSystem;
using Volo.Abp.Caching;
using Volo.Abp.Commercial.SuiteTemplates;
using Volo.Abp.Emailing;
using Volo.Abp.EventBus.RabbitMq;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Gdpr;
using Volo.Abp.Identity;
using Volo.Abp.LanguageManagement;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.PermissionManagement.Identity;
using Volo.Abp.PermissionManagement.OpenIddict;
using Volo.Abp.SettingManagement;
using Volo.Abp.TextTemplateManagement;
using Volo.AIManagement;
using Volo.AIManagement.Ollama;
using Volo.AIManagement.OpenAI;
using Volo.AIManagement.VectorStores.Pgvector;
using Volo.AIManagement.VectorStores.Qdrant;
using Volo.Chat;
using Volo.CmsKit;
using Volo.CmsKit.Newsletters;
using Volo.FileManagement;
using Volo.Saas;

namespace Medo;

[DependsOn(
    typeof(MedoDomainSharedModule),
    typeof(AbpAuditLoggingDomainModule),
    typeof(AbpCachingModule),
    typeof(AbpBackgroundJobsDomainModule),
    typeof(AbpFeatureManagementDomainModule),
    typeof(AbpPermissionManagementDomainIdentityModule),
    typeof(AbpPermissionManagementDomainOpenIddictModule),
    typeof(AbpSettingManagementDomainModule),
    typeof(AbpEmailingModule),
    typeof(AbpIdentityProDomainModule),
    typeof(AbpOpenIddictProDomainModule),
    typeof(SaasDomainModule),
    typeof(ChatDomainModule),
    typeof(TextTemplateManagementDomainModule),
    typeof(LanguageManagementDomainModule),
    typeof(FileManagementDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(AbpGdprDomainModule),
    typeof(CmsKitProDomainModule),
    typeof(AIManagementDomainModule),
    typeof(AIManagementOpenAIModule),
    typeof(AIManagementOllamaModule),
    typeof(AIManagementPgvectorModule),
    typeof(AIManagementQdrantVectorStoreModule),
    typeof(BlobStoringDatabaseDomainModule),
    typeof(AbpBlobStoringFileSystemModule),
    //Custom For Medo
    typeof(AbpEventBusRabbitMqModule),
    typeof(NotificationModuleDomainModule),
    typeof(EntityDynamicFieldModuleDomainModule),
    typeof(BaseModuleDomainModule),
    typeof(AttachmentModuleDomainModule)
    )]
public class MedoDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        Configure<AbpMultiTenancyOptions>(options =>
        {
            options.IsEnabled = MultiTenancyConsts.IsEnabled;
        });

        Configure<NewsletterOptions>(options =>
        {
            options.AddPreference(
                "Newsletter_Default",
                new NewsletterPreferenceDefinition(
                    LocalizableString.Create<MedoResource>("NewsletterPreference_Default"),
                    privacyPolicyConfirmation: LocalizableString.Create<MedoResource>("NewsletterPrivacyAcceptMessage")
                )
            );
        });

        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container =>
            {
                container.UseFileSystem(fileSystem =>
                {
                    fileSystem.BasePath = "../../../Medo_files";
                });
            });
        });

        //Custom For Medo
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

                container.UseDatabase();
            });
        });

        //Custom For Medo
        //#if DEBUG
        //  context.Services.Replace(ServiceDescriptor.Singleton<IEmailSender, NullEmailSender>());
        //#endif
    }
}
