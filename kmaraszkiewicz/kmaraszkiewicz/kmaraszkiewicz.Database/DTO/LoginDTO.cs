using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.Database.DTO
{
	public class LoginDTO
	{
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), Name = "Login")]
		[MaxLength(50, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string Login { get; set; }

		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[Display(ResourceType = typeof(LocalizationResource), Name = "Password")]
		[MaxLength(50, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string Password { get; set; }
	}
}
