using System;
using System.IO;
using System.Threading.Tasks;
using FluentResults;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySiteBlazorUI.Services.Implementations;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Components
{
    public class ResumeComponent : SharedComponent
    {
        [Inject]
        public IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        public IResumeService ResumeService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public ICvHttpService CvHttpService { get; set; } = default!;   

        protected ResumeResponse? resumeResponse { get; set; }

        protected override string BodyClassName => "about";

        protected override async Task OnInitializedAsync()
        {
            resumeResponse = await ResumeService.GetAsync();
        }

        public async Task DownloadCV()
        {
            Result<byte[]> pdfBytesResult = await CvHttpService.GetAsync();

            if (pdfBytesResult.IsFailed)
            {
                Console.WriteLine(pdfBytesResult.Errors);

                return;
            }

            string dataUrl = $"data:application/pdf;base64,{Convert.ToBase64String(pdfBytesResult.Value)}";

            await JsRuntime.InvokeVoidAsync("downloadPdf", dataUrl, "cv.pdf");
        }

        public string PrintDate(DateTime? datetime)
        {
            if (!datetime.HasValue)
                return "Current";

            return datetime.Value.ToString("yyyy-MM-dd");
        }
    }
}