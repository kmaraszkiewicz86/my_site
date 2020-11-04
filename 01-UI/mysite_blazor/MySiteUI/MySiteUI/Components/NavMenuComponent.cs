using Microsoft.AspNetCore.Components;
using MySiteUI.Models.Enums;
using MySiteUI.Services.Caches;

namespace MySiteUI.Components
{
    public class NavMenuComponent : ComponentBase
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public INavigationCssForLinkCache NavigationCssForLinkCache { get; set; }

        public string GetCssValueForLink(LinkName linkName)
        {
            return NavigationCssForLinkCache.GetCssForLink(linkName);
        }
    }
}
