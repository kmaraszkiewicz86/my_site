using MediatR;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GetContactDataQueryHandler : IRequestHandler<GetContactDataQuery, ContactResponse>
	{
		private readonly IPersonalDataService _personalDataService;

		public GetContactDataQueryHandler(IPersonalDataService personalDataService)
		{
			_personalDataService = personalDataService;
		}

		public async Task<ContactResponse> Handle(GetContactDataQuery request, CancellationToken cancellationToken)
		{
			return await _personalDataService.GetContactDataAsync();
		}
	}
}
