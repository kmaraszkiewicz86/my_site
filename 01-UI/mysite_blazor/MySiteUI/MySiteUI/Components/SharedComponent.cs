using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteUI.Extensions;

namespace MySiteUI.Components
{
    public class SharedComponent: ComponentBase
    {
        [Inject]
        public IJSRuntime JsRuntime { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            Debug.WriteLine("after render");

            if (firstRender)
            {
                Debug.WriteLine("first render");
                await JsRuntime.ExecuteRequiredJavascriptFunctionsAsync();
                StateHasChanged();
            }
        }
    }
}