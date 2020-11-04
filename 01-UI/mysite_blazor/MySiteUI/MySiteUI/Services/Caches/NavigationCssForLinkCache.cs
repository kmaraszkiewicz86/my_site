using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MySiteUI.Models.Enums;

namespace MySiteUI.Services.Caches
{
    public class NavigationCssForLinkCache : INavigationCssForLinkCache
    {
        public string PageName { get; private set; }

        [Inject]
        private NavigationManager NavigationManager { get; set; }

        //public NavigationCssForLinkCache(
        //    NavigationManager navigationManager) 
        //{
        //    //NavigationManager = navigationManager;
        //    NavigationManager.LocationChanged += _navigationManager_LocationChanged;
        //}

        private void _navigationManager_LocationChanged(object sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
        {
            PageName = e.Location;
        }

        public string GetCssForLink(LinkName linkName)
        {
            PageName = "asdasdasdasdaa";

            if (PageName == linkName.ToString())
            {
                return "active";
            }

            return "";
        }
    }
}
