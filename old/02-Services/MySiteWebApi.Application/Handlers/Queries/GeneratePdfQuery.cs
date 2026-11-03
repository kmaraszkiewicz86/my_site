using MediatR;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Application.Handlers.Queries
{
	public class GeneratePdfQuery : IRequest<byte[]>
    {
        public ApplicationLanguageType Type { get; set; }
    }
}
