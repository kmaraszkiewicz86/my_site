using MySiteShared.Models.Responses;

namespace MySiteShared.Services.Interfaces
{
    public interface IPersonalDataService
    {
        BasicPersonalDataResponse GetBasicData();

        ContactResponse GetContactData();
    }
}