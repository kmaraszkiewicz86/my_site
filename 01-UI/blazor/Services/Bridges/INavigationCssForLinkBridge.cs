using MySiteBlazorUI.Models.Enums;

namespace MySiteBlazorUI.Services.Bridges
{
    public interface INavigationCssForLinkBridge
    {
        LinkName CurrentLinkName { get; set; }

        string GetCssActiveClassOrDefaultForLink(LinkName linkName);

        void SetUpActiveLinkNameBasedOnUrl();
    }
}