using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteUI.Extensions;

namespace MySiteUI.Components
{
    public class AboutMeComponent: ComponentBase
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
