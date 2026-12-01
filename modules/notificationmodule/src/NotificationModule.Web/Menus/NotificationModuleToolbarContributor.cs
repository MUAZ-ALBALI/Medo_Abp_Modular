using Microsoft.Extensions.DependencyInjection;
using NotificationModule.Web.Components.Notification;
using System.Threading.Tasks;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared.Toolbars;
using Volo.Abp.LeptonX.Shared;
using Volo.Abp.Users;

namespace NotificationModule.Web.Menus;

public class NotificationModuleToolbarContributor : IToolbarContributor
{
    public virtual Task ConfigureToolbarAsync(IToolbarConfigurationContext context)
    {
        if (context.Toolbar.Name == LeptonXToolbars.Main)
        {
            if (context.ServiceProvider.GetRequiredService<ICurrentUser>().IsAuthenticated)
            {
                context.Toolbar.Items.Add(new ToolbarItem(typeof(NotificationViewComponent)));
            }
        }
        else if (context.Toolbar.Name == LeptonXToolbars.MainMobile)
        {
            if (context.ServiceProvider.GetRequiredService<ICurrentUser>().IsAuthenticated)
            {
                context.Toolbar.Items.Add(new ToolbarItem(typeof(NotificationViewComponent)));
            }
        }

        return Task.CompletedTask;
    }
}
