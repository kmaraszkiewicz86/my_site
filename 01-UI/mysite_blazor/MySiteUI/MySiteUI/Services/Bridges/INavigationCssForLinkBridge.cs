using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MySiteUI.Models.Enums;

namespace MySiteUI.Services.Caches
{
    public interface INavigationCssForLinkBridge
    {
        LinkName CurrentLinkName { get; set; }

        string GetCssActiveClassOrDefaultForLink(LinkName linkName);

        void SetUpActiveLinkNameBasedOnUrl();
    }
}