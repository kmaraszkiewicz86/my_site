using MediatR;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GetContactDataQueryHandler : IRequestHandler<GetContactDataQuery, ContactResponse>
	{
		private readonly IPersonalDataQuery _personalDataService;

		public GetContactDataQueryHandler(IPersonalDataQuery personalDataService)
		{
			_personalDataService = personalDataService;
		}

		public async Task<ContactResponse> Handle(GetContactDataQuery request, CancellationToken cancellationToken)
		{
			return await _personalDataService.GetContactDataAsync();
		}
	}
}
