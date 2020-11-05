using System;
using Microsoft.AspNetCore.Components;
using MySiteUI.Models.Enums;

namespace MySiteUI.Services.Caches
{
    public class NavigationCssForLinkBridge : INavigationCssForLinkBridge
    {
        public LinkName CurrentLinkName { get; set; }

        private NavigationManager _navigationManager;

        public NavigationCssForLinkBridge(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        public void SetUpActiveLinkNameBasedOnUrl()
        {
            string pageName = GetPageNameBaseOnUrl();

            SetCurrentActiveLinkName(pageName);
        }

        public string GetCssActiveClassOrDefaultForLink(LinkName linkName)
        {
            return CurrentLinkName == linkName ? "active" : "";
        }

        private void SetCurrentActiveLinkName(string pageName)
        {
            CurrentLinkName = LinkName.None;

            if (Enum.TryParse(pageName, out LinkName currentLinkName))
            {
                CurrentLinkName = currentLinkName;
            }
            else if (string.IsNullOrWhiteSpace(pageName))
            {
                CurrentLinkName = LinkName.Home;
            }
        }

        private string GetPageNameBaseOnUrl()
        {
            string[] urlParts = _navigationManager.Uri.Split("/");

            if (urlParts.Length >= 3)
            {
                return _navigationManager.Uri.Split("/")[3];
            }

            return string.Empty;
        }
    }
}