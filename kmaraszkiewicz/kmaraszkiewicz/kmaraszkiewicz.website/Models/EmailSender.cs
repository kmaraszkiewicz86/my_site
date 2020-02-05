using System.Net;
using System.Net.Mail;

namespace kmaraszkiewicz.website.Models
{
	public class EmailSender
	{
		public static bool Send (EmailModel emailModel)
		{
			try
			{
				MailMessage mail = new MailMessage("mysite@krzysztof-maraszkiewicz.pl", "kmaras209@gmail.com");
				SmtpClient client = new SmtpClient();
				client.Port = 25;
				client.DeliveryMethod = SmtpDeliveryMethod.Network;
				client.UseDefaultCredentials = false;
				client.Credentials = new NetworkCredential("mysite@krzysztof-maraszkiewicz.pl",
					"2Le;jb8u2TlY");
				client.Host = "smtp.webio.pl";
				mail.Subject = emailModel.Subject;
				mail.Body = string.Format("Wiadomosci od: pseudonim => {0}, email => {1} \n tresc => {2}",
					emailModel.Name, emailModel.Email, emailModel.Message);
				client.Send(mail);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}