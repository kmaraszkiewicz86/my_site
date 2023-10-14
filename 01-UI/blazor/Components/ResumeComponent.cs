using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Components
{
    public class ResumeComponent : SharedComponent
    {
        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public IResumeService ResumeService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        protected ResumeResponse resumeResponse { get; set; }

        protected override string BodyClassName => "about";

        protected override async Task OnInitializedAsync()
        {
            resumeResponse = await ResumeService.GetAsync();
        }

        public async Task DownloadCV()
        {
            var pdfpath = Path.Combine(NavigationManager.BaseUri, resumeResponse.CvPath);

            await JsRuntime.InvokeVoidAsync("downloadPdf",
                new string[] { pdfpath });
        }

        public string PrintDate(DateTime? datetime)
        {
            if (!datetime.HasValue)
                return "Current";

            return datetime.Value.ToString("yyyy-MM-dd");
        }
    }
}