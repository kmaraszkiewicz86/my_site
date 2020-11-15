using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteUI.Extensions;

namespace MySiteUI.Components
{
    public class SharedComponent: ComponentBase
    {
        [Inject]
        public IJSRuntime JsRuntime { get; set; }

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                JsRuntime.ExecuteRequiredJavascriptFunctions();
                StateHasChanged();
            }
        }
    }
}