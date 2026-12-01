using System.Threading.Tasks;
using Volo.Abp.UI.Navigation;

namespace AttachmentModule.Web.Menus;

public class AttachmentModuleMenuContributor : IMenuContributor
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
        //context.Menu.AddItem(new ApplicationMenuItem(AttachmentModuleMenus.Prefix, displayName: "AttachmentModule", "~/AttachmentModule", icon: "fa fa-globe"));

        return Task.CompletedTask;
    }
}
