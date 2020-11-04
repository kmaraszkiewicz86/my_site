using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace MySiteUI.Components
{
    public class NavMenuComponent : ComponentBase
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        public Dictionary<LinkName, string> LinksCssClasses = new Dictionary<LinkName, string>
        {
            { LinkName.Home, "" },
            { LinkName.AboutMe, "" },
            { LinkName.Resume, "" },
            { LinkName.Contact, "" },
        };

        public void ClickTest(LinkName linkName)
        {
            foreach (var linkCssClasses in LinksCssClasses)
            {
                LinksCssClasses[linkCssClasses.Key] = string.Empty;
            }

            LinksCssClasses[linkName] = "active";
        }
    }

    public enum LinkName
    {
        None = 0,
        Home = 1,
        AboutMe = 2,
        Resume = 3,
        Contact = 4
    }
}
