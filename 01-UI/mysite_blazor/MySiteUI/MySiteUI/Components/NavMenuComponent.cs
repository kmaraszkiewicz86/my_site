using Microsoft.AspNetCore.Components;
using MySiteUI.Models.Enums;
using MySiteUI.Services.Caches;

namespace MySiteUI.Components
{
    public class NavMenuComponent : ComponentBase
    {
        [Inject]
        public INavigationCssForLinkBridge NavigationCssForLinkCache { get; set; }

        protected override void OnInitialized()
        {
            NavigationCssForLinkCache.SetUpActiveLinkNameBasedOnUrl();
        }

        public void ClickOnLink(LinkName linkName)
        {
            NavigationCssForLinkCache.CurrentLinkName = linkName;
            StateHasChanged();
        }

        public string GetCssValueForLink(LinkName linkName)
        {
            return NavigationCssForLinkCache.GetCssActiveClassOrDefaultForLink(linkName);
        }
    }
}
