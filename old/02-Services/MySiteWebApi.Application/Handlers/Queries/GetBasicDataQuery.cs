using MediatR;
using MySiteShared.Models.Responses;

namespace MySiteWebApi.Application.Handlers.Queries
{
	public class GetBasicDataQuery : IRequest<BasicPersonalDataResponse>
	{
	}
}
