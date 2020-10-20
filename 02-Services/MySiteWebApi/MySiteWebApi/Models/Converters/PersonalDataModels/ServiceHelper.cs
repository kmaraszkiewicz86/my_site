using MySiteWebApi.Models.PersonalDataModels.Entities;
using MySiteWebApi.Models.PersonalDataModels.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class ServiceHelper
    {
        public static ServiceResponse ToServiceResponse(
            this Service service)
        {
            return new ServiceResponse
            {
                Id = service.Id,
                Title = service.Title,
                Description = service.Description,
                IconName = service.IconName,
                Priority = service.Priority,
                PersonalDataId = service.PersonalDataId
            };
        }

        public static IEnumerable<ServiceResponse> ToServiceResponseList(
            this IEnumerable<Service> services)
        {
            return services?.Select(ToServiceResponse) ?? new List<ServiceResponse>();
        }
    }
}
