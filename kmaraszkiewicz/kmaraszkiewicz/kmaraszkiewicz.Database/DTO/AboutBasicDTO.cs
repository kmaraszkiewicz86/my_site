using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Localization;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.Database.DTO
{
	public class AboutBasicDTO
	{
		public int Id { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "MainTitle")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[MaxLength(150, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string MainTitle { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "JobPosition")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[MaxLength(250, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string JobPosition { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "LinkedInLink")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[MaxLength(250, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string LinkedInLink { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "Email")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[MaxLength(250, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string Email { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "Phone")]
		[RegularExpression(
			@"(\d{3,3}[-\s]*\d{3,3}[-\s]*\d{3,3})|(\d{3,3}[-\s]*\d{2,2}[-\s]*\d{2,2}[-\s]*\d{2,2})", 
			ErrorMessageResourceType = typeof(LocalizationResource), 
			ErrorMessageResourceName = "IncorrectPhoneFormat")]
		[MaxLength(15, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string Phone { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "ShortDesc")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		[MaxLength(150, ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "MaxLengthErrorMessage")]
		public string ShortDesc { get; set; }

		[Display(ResourceType = typeof(LocalizationResource), Name = "LonDesc")]
		[Required(ErrorMessageResourceType = typeof(LocalizationResource), ErrorMessageResourceName = "RequiredErrorMessage")]
		public string LonDesc { get; set; }
	}
}
