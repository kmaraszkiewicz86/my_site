using MySiteShared.Models.Responses;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IPersonalDataService: IBaseService<PersonalDataResponse>
    {
        BasicPersonalDataResponse GetBasicData();
    }
}