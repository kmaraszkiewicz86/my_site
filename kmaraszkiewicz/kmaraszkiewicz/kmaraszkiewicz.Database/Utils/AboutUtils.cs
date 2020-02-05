using kmaraszkiewicz.Database.Database;
using kmaraszkiewicz.Database.DTO;

namespace kmaraszkiewicz.Database.Utils
{
	public static class AboutUtils
	{
		public static AboutBasicDTO ToAboutDTO(this About about)
		{
			if (about == null)
				return null;

			return new AboutBasicDTO()
			{
				Email = about.Email,
				JobPosition = about.JobPosition,
				LinkedInLink = about.LinkedInLink,
				MainTitle = about.MainTitle,
				LonDesc = about.LonDesc,
				ShortDesc = about.ShortDesc
			};
		}

		public static About ToAbout(this AboutBasicDTO aboutDto)
		{
			if (aboutDto == null)
				return null;

			return new About()
			{
				Email = aboutDto.Email,
				JobPosition = aboutDto.JobPosition,
				LinkedInLink = aboutDto.LinkedInLink,
				MainTitle = aboutDto.MainTitle,
				LonDesc = aboutDto.LonDesc,
				ShortDesc = aboutDto.ShortDesc
			};
		}
	}
}
