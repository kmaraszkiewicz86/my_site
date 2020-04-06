using System.Net;
using System.Net.Mail;

namespace MySite.Models
{
	public class EmailSender
	{
		public static bool Send (EmailModel emailModel)
		{
			try
			{
				var mail = new MailMessage("mysite@izabelamaraszkiewiczit.hostingasp.pl", "kmaraszkiewicz86@gmail.com");
                var client = new SmtpClient
                {
                    Port = 25,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential("mysite@izabelamaraszkiewiczit.hostingasp.pl",
						"mySite123@webio.pl"),
                    Host = "smtp.webio.pl"
                };

                mail.Subject = "Message from kmaraszkiewicz site";
				mail.Body =
                    $"Messages from: username => {emailModel.Name}, email => {emailModel.Email} \n content => {emailModel.Message}";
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