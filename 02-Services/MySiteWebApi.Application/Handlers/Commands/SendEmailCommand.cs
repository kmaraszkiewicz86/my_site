using MediatR;
using MySiteShared.Models.Requests;

namespace MySiteWebApi.Application.Handlers.Commands
{
	public class SendEmailCommand : IRequest
	{
		public EmailRequest Model { get; }

		public SendEmailCommand(EmailRequest model)
		{
			Model = model;
		}
	}
}
