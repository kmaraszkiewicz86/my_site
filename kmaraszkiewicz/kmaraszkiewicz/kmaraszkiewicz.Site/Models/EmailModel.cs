using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using kmaraszkiewicz.Site.Properties;

namespace kmaraszkiewicz.Site.Models
{
	public class EmailModel
	{
		[Display(ResourceType = typeof(LocalizationResource), Name = "Name")]
		[MaxLength(50, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLenghtMessage")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredMessage")]
		public string Name { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "Email")]
		[EmailAddress(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "EmailAdressMessage")]
		[MaxLength(100, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLenghtMessage")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredMessage")]
		public string Email { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "Subject")]
		[MaxLength(100, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLenghtMessage")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredMessage")]
		public string Subject { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "Message")]
		[MaxLength(500, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLenghtMessage")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredMessage")]
		public string Message { get; set; }

		public EmailModel()
		{

		}

		/// <summary>Record Constructor</summary>
		/// <param name="name"><see cref="Name"/></param>
		/// <param name="email"><see cref="Email"/></param>
		/// <param name="subject"><see cref="Subject"/></param>
		/// <param name="message"><see cref="Message"/></param>
		public EmailModel(string name, string email, string subject, string message)
		{
			Name = name;
			Email = email;
			Subject = subject;
			Message = message;
		}
	}
}