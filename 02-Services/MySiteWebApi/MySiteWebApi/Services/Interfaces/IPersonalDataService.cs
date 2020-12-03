using MySiteShared.Models.Responses;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IPersonalDataService
    {
        PersonalDataResponse Get();

        BasicPersonalDataResponse GetBasicData();

        ContactResponse GetContactData();
    }
}