using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MySiteShared.Models.Responses;
using MySiteUI.Services.Interfaces;

namespace MySiteUI.Components
{
    public class ContactComponent : SharedComponent
    {
        [Inject]
        public IContactDataService ContactDataService { get; set; }

        public ContactResponse ContactResponse { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ContactResponse = await ContactDataService.Get();
        }
    }
}
