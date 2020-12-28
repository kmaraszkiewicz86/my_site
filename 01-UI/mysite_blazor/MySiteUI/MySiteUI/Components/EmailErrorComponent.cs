using System;
using Microsoft.AspNetCore.Components;

namespace MySiteUI.Components
{
    public class EmailErrorComponent : ComponentBase
    {
        [Parameter]
        public string ErrorMessage { get; set; }

        [Parameter]
        public bool IsValid { get; set; }

        [Parameter]
        public bool IsSent { get; set; }
    }
}
