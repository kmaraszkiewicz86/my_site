using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Responses;
using MySiteUI.Extensions;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class AboutComponent : SharedComponent
    {
        [Inject]
        public IPersonalDataService PersonalDataService { get; set; }

        public PersonalDataResponse PersonalDataResponse { get; set; }

        protected override async Task OnInitializedAsync()
        {
            PersonalDataResponse = await PersonalDataService.GetAsync();
        }
    }
}
