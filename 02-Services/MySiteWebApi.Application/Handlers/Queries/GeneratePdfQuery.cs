using MediatR;
using MySiteShared.Models.Responses;

namespace MySiteWebApi.Application.Handlers.Queries
{
    public class GetResumeDataQuery : IRequest<ResumeResponse?>
    {

    }

	public class GeneratePdfQuery : IRequest<byte[]>
    {
    }
}
