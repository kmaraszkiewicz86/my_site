using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace MySiteUI.Extensions
{
    public static class JsRuntimeExtension
    {
        private static readonly string[] _scriptPaths = new string[] {
                "scriptInitializer"
        };

        public static async Task ExecuteRequiredJavascriptFunctionsAsync(this IJSRuntime jsRuntime)
        {
            foreach (var scriptPath in _scriptPaths)
            {
                await jsRuntime.InvokeVoidAsync(scriptPath);
            }
        }
    }
}