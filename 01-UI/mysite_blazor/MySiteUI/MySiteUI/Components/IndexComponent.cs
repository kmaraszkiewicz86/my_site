using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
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