using Medo.Localization;
using Medo.Permissions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Volo.Abp.AuditLogging.Web.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.LanguageManagement.Navigation;
using Volo.Abp.OpenIddict.Pro.Web.Menus;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.TextTemplateManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.AIManagement.Web.Menus;
using Volo.CmsKit.Pro.Admin.Web.Menus;
using Volo.FileManagement.Web.Navigation;
using Volo.Saas.Host.Navigation;
namespace Medo.Web.Menus;

public class MedoMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<MedoResource>();
        //Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                MedoMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );
        //HostDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                MedoMenus.HostDashboard,
                l["Menu:Dashboard"],
                "~/HostDashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(MedoPermissions.Dashboard.Host)
        );
        //TenantDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                MedoMenus.TenantDashboard,
                l["Menu:Dashboard"],
                "~/Dashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(MedoPermissions.Dashboard.Tenant)
        );
        //Saas
        context.Menu.SetSubItemOrder(SaasHostMenuNames.GroupName, 3);

        //CMS
        context.Menu.SetSubItemOrder(CmsKitProAdminMenus.GroupName, 4);

        //File management
        context.Menu.SetSubItemOrder(FileManagementMenuNames.GroupName, 5);
        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;
        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);
        //Administration->OpenIddict
        administration.SetSubItemOrder(OpenIddictProMenus.GroupName, 3);
        //Administration->Language Management
        administration.SetSubItemOrder(LanguageManagementMenuNames.GroupName, 4);
        //Administration->AI Management
        administration.SetSubItemOrder(AIManagementMenus.GroupName, 5);
        //Administration->Text Template Management
        administration.SetSubItemOrder(TextTemplateManagementMainMenuNames.GroupName, 6);
        //Administration->Audit Logs
        administration.SetSubItemOrder(AbpAuditLoggingMainMenuNames.GroupName, 7);
        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 8);

        context.Menu.AddItem(
            new ApplicationMenuItem(
                "BooksStore",
                l["Menu:Medo"],
                icon: "fa fa-book"
            ).AddItem(
                new ApplicationMenuItem(
                    "BooksStore.Books",
                    l["Menu:Books"],
                    url: "/Books"
                ).RequirePermissions(MedoPermissions.Books.Default)
            ).AddItem(
                new ApplicationMenuItem(
                    "BooksStore.Authors",
                    l["Menu:Authors"],
                    url: "/Authors"
                ).RequirePermissions(MedoPermissions.Authors.Default)
            )
        );

        //Custom For Medo
        #region Custom Added

        administration.AddItem(new ApplicationMenuItem(MedoMenus.HealthChecks, l["Menu:HealthChecks"],
             icon: "fa-solid fa-heart-circle-check", url: "/health-ui", target: "_blank", order: 100)
            .RequirePermissions(MedoPermissions.HealthChecks));

        administration.AddItem(new ApplicationMenuItem(MedoMenus.Seq, l["Menu:Seq"],
             icon: "fa-solid fa-circle", url: "http://localhost:5341", target: "_blank", order: 101)
            .RequirePermissions(MedoPermissions.Seq));

        var _httpContextAccessor = context.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        var request = _httpContextAccessor.HttpContext.Request;
        var enabled = request.Cookies.ContainsKey("EnableMiniProfiler");
        administration.AddItem(new ApplicationMenuItem(MedoMenus.MiniProfiler, l[$"Menu:MiniProfiler.{(enabled ? "Disable" : "Enable")}"],
            icon: "fa-solid fa-circle", url: $"/mini-profiler/enable?returnUrl={Uri.EscapeDataString(request.Path + request.QueryString)}", order: 102)
            .RequirePermissions(MedoPermissions.MiniProfiler));
        if (enabled)
            administration.AddItem(new ApplicationMenuItem(MedoMenus.MiniProfiler, l["Menu:MiniProfiler.Results"],
                icon: "fa-solid fa-circle", url: "/mini-profiler-resources/results-index", target: "_blank", order: 103)
                .RequirePermissions(MedoPermissions.MiniProfiler));

        administration.AddItem(new ApplicationMenuItem(MedoMenus.Hangfire, l["Menu:Hangfire"],
            icon: "fa-solid fa-circle", url: "/hangfire", target: "_blank", order: 104)
            .RequirePermissions(MedoPermissions.Hangfire));

        #endregion

        return Task.CompletedTask;
    }
}
