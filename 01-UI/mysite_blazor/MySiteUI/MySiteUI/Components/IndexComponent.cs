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

        public BasicPersonalDataResponse BasicPersonalData { get; set; }

        protected override async Task OnInitializedAsync()
        {
            BasicPersonalData = await BasicPersonalDataService.GetAllAsync();
        }
    }
}