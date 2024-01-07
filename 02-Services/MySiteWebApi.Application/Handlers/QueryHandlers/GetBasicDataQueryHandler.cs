using MediatR;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GetBasicDataQueryHandler : IRequestHandler<GetBasicDataQuery, BasicPersonalDataResponse>
	{
		private readonly IPersonalDataQuery _personalDataService;

		public GetBasicDataQueryHandler(IPersonalDataQuery personalDataService)
		{
			_personalDataService = personalDataService;
		}

		public async Task<BasicPersonalDataResponse> Handle(GetBasicDataQuery request, CancellationToken cancellationToken)
		{
			return await _personalDataService.GetBasicDataAsync(ApplicationLanguageType.En);
		}
	}
}
