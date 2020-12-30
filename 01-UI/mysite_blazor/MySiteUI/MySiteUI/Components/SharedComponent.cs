using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace MySiteUI.Components
{
    public abstract class SharedComponent: ComponentBase
    {
        [Inject]
        public IJSRuntime JsRuntime { get; set; }

        protected abstract string BodyClassName { get; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await JsRuntime.InvokeVoidAsync("changeBodyClassName", new string[] { BodyClassName });
            await base.OnAfterRenderAsync(firstRender);
        }
    }
}