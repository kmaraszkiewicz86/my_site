using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Components
{
    public class IndexComponent : SharedComponent
    {
        [Inject]
        public IBasicPersonalDataService BasicPersonalDataService { get; set; }

        protected BasicPersonalDataResponse basicPersonalDataResponse;

        protected override string BodyClassName => "home";

        protected override async Task OnInitializedAsync()
        {
            basicPersonalDataResponse = await BasicPersonalDataService.GetAllAsync();
        }
    }
}