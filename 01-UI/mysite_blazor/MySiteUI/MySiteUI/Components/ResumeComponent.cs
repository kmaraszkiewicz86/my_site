using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class ResumeComponent : SharedComponent
    {
        [Inject]
        public IResumeService _resumeService { get; set; }

        public ResumeResponse ResumeResponse { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ResumeResponse = await _resumeService.GetAsync();
        }

        public void DownloadCV()
        {
            var cvToDownload = ResumeResponse.CvPath;

            //todo: add some logic for download cv file
        }

        public string PrintDate(DateTime? datetime)
        {
            if (!datetime.HasValue)
                return "Current";

            return datetime.Value.ToString("yyyy-MM-dd");
        }
    }
}
