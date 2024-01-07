using MediatR;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GetResumeDataQueryHandler : IRequestHandler<GetResumeDataQuery, ResumeResponse?>
	{
		private readonly IResumeQuery _service;

		public GetResumeDataQueryHandler(IResumeQuery service)
		{
			_service = service;
		}

		public async Task<ResumeResponse?> Handle(GetResumeDataQuery request, CancellationToken cancellationToken)
			=> await _service.GetAsync(ApplicationLanguageType.En);
	}
}
