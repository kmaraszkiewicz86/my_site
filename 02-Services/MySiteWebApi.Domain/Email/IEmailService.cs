using MySiteShared.Models.Requests;

namespace MySiteWebApi.Domain.Email
{
	public interface IEmailService
	{
		void Send(EmailRequest model);
	}
}