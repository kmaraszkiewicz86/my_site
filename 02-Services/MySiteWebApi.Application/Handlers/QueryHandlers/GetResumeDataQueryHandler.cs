using MediatR;
using MySiteShared.Models.Responses;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Domain.Database.Queries;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GetResumeDataQueryHandler : IRequestHandler<GetResumeDataQuery, ResumeResponse?>
	{
		private readonly IResumeService _service;

		public GetResumeDataQueryHandler(IResumeService service)
		{
			_service = service;
		}

		public async Task<ResumeResponse?> Handle(GetResumeDataQuery request, CancellationToken cancellationToken)
			=> await _service.GetAsync();
	}
}
