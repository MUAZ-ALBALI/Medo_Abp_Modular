using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace BaseModule.Web.Menus;

public class BaseModuleMenuContributor : IMenuContributor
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
        //context.Menu.AddItem(new ApplicationMenuItem(BaseModuleMenus.Prefix, displayName: "BaseModule", "~/BaseModule", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }
}
