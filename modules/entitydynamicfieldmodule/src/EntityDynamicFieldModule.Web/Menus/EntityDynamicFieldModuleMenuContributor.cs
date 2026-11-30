using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace EntityDynamicFieldModule.Web.Menus;

public class EntityDynamicFieldModuleMenuContributor : IMenuContributor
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
        context.Menu.AddItem(new ApplicationMenuItem(EntityDynamicFieldModuleMenus.Prefix, displayName: "EntityDynamicFieldModule", "~/EntityDynamicFieldModule", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }
}
