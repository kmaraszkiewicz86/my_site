using Microsoft.AspNetCore.Components;
using MySiteBlazorUI.Services.Interfaces;
using MySiteShared.Models.Responses;

namespace MySiteBlazorUI.Components
{
    public class ContactComponent : SharedComponent
    {
        [Inject]
        public IContactDataService ContactDataService { get; set; } = default!;

        public ContactResponse? ContactResponse { get; set; }

        protected override string BodyClassName => "contact";

        protected override async Task OnInitializedAsync()
        {
            ContactResponse = await ContactDataService.GetAsync();
        }
    }
}