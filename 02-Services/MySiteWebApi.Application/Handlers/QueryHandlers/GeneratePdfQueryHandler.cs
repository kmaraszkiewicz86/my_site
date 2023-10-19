using MediatR;
using MySiteWebApi.Application.Handlers.Queries;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Application.Handlers.QueryHandlers
{
	public class GeneratePdfQueryHandler : IRequestHandler<GeneratePdfQuery, byte[]>
    {
        private readonly IPdfCvService _cvService;

        public GeneratePdfQueryHandler(IPdfCvService cvService)
        {
            _cvService = cvService;
        }

        public async Task<byte[]> Handle(GeneratePdfQuery request, CancellationToken cancellationToken)
            => await _cvService.CreatePdfAsync();
	}
}
