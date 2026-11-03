using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Mappers
{
	public static class ServiceMapper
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