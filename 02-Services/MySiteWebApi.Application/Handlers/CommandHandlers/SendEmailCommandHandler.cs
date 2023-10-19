using MediatR;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Application.Handlers.Commands;

namespace MySiteWebApi.Application.Handlers.CommandHandlers
{
	public class SendEmailCommandHandler : IRequestHandler<SendEmailCommand>
	{
		private readonly IEmailService _service;

		public SendEmailCommandHandler(IEmailService service)
		{
			_service = service;
		}

		public Task Handle(SendEmailCommand request, CancellationToken cancellationToken)
		{
			_service.Send(request.Model);
			return Task.CompletedTask;
		}
	}
}
