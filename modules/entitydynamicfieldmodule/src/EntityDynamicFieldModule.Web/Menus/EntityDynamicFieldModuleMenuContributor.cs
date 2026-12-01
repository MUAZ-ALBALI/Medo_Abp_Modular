using EntityDynamicFieldModule.Localization;
using EntityDynamicFieldModule.Permissions;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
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
        var l = context.GetLocalizer<EntityDynamicFieldModuleResource>();

        var administration = context.Menu.GetAdministration();

        administration.AddItem(new ApplicationMenuItem(EntityDynamicFieldModuleMenus.EntityDynamicFields, l["Menu:EntityDynamicFields"],
                icon: "fa-solid fa-circle", url: "/EntityDynamicField/EntityDynamicFields", order: 11).RequirePermissions(EntityDynamicFieldModulePermissions.Default));

        return Task.CompletedTask;
    }
}
