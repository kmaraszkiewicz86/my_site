using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class IndexComponent : ComponentBase
    {
        [Inject]
        public IBasicPersonalDataService BasicPersonalDataService { get; set; }

        protected BasicPersonalDataResponse basicPersonalDataResponse;

        protected override async Task OnInitializedAsync()
        {
            basicPersonalDataResponse = await BasicPersonalDataService.GetAllAsync();
        }
    }
}