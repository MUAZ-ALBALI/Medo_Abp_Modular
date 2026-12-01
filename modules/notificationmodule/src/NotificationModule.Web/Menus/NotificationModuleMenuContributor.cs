using NotificationModule.Localization;
using NotificationModule.Permissions;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.UI.Navigation;

namespace NotificationModule.Web.Menus;

public class NotificationModuleMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<NotificationModuleResource>();

        var administration = context.Menu.GetAdministration();

        administration.AddItem(new ApplicationMenuItem(NotificationModuleMenus.Sms, l["Menu:Sms"],
            icon: "fa-solid fa-circle", url: "/Notification/Sms", order: 12).RequirePermissions(NotificationModulePermissions.Sms));

        return Task.CompletedTask;
    }
}
