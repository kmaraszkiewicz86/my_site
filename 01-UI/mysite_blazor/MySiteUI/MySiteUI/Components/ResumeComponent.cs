using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteShared.Models.Responses;
using MySiteUI.Extensions;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class ResumeComponent : SharedComponent
    {
        [Inject]
        public IResumeService ResumeService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        public ResumeResponse ResumeResponse { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ResumeResponse = await ResumeService.GetAsync();
        }

        public async Task DownloadCV()
        {
            var pdfpath = Path.Combine(NavigationManager.BaseUri, ResumeResponse.CvPath);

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
