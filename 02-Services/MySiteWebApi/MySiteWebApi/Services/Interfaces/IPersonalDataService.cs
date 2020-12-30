using MySiteShared.Models.Responses;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IPersonalDataService
    {
        BasicPersonalDataResponse GetBasicData();

        ContactResponse GetContactData();
    }
}