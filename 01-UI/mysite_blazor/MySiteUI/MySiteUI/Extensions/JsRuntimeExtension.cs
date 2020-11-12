using Microsoft.JSInterop;

namespace MySiteUI.Extensions
{
    public static class JsRuntimeExtension
    {
        private static readonly string[] _scriptPaths = new string[] {
                "scriptInitializer"
        };

        public static void ExecuteRequiredJavascriptFunctions(this IJSRuntime jsRuntime)
        {
            foreach (var scriptPath in _scriptPaths)
            {
                jsRuntime.InvokeVoidAsync(scriptPath);
            }
        }
    }
}