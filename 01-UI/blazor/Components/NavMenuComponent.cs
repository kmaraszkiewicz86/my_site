using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteBlazorUI.Models.Enums;
using MySiteBlazorUI.Services.Bridges;

namespace MySiteBlazorUI.Components
{
    public class NavMenuComponent : ComponentBase
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public INavigationCssForLinkBridge NavigationCssForLinkCache { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        protected bool hideMobileMenu = true;

        protected string mobileMenuStyle
        {
            get
            {
                return hideMobileMenu ? "display: none;" : "";
            }
        }

        protected string mobileMenuCheckboxValue
        {
            get
            {
                return hideMobileMenu ? "" : "checked";
            }
        }

        protected override void OnInitialized()
        {
            NavigationCssForLinkCache.SetUpActiveLinkNameBasedOnUrl();
        }

        protected override void OnAfterRender(bool firstRender)
        {
            hideMobileMenu = true;
        }

        public void ClickOnLink(LinkName linkName)
        {
            NavigationCssForLinkCache.CurrentLinkName = linkName;
            hideMobileMenu = true;
            StateHasChanged();
        }

        public void ToggleMobileMenu()
        {
            hideMobileMenu = !hideMobileMenu;
            StateHasChanged();
        }

        public string GetCssValueForLink(LinkName linkName)
        {
            return NavigationCssForLinkCache.GetCssActiveClassOrDefaultForLink(linkName);
        }
    }
}
