using System.Collections.Generic;
using MySiteUI.Models.Enums;

namespace MySiteUI.Services.Caches
{
    public interface INavigationCssForLinkCache
    {
        string PageName { get; }

        string GetCssForLink(LinkName linkName);
    }
}