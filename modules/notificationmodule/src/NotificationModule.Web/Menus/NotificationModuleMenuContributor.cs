using System.Threading.Tasks;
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
        //Add main menu items.
        context.Menu.AddItem(new ApplicationMenuItem(NotificationModuleMenus.Prefix, displayName: "NotificationModule", "~/NotificationModule", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }
}
