using kmaraszkiewicz.Database.Database;
using kmaraszkiewicz.Database.Dependency;
using kmaraszkiewicz.Database.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using kmaraszkiewicz.Database.Utils;
using System.Data.Entity;

namespace kmaraszkiewicz.Database.Core
{
	public class AboutService : CoreService, IAboutService
	{
		private bool IsChanged = false;

		public void UpdateBasic(AboutBasicDTO updatedAboutItem)
		{
			var aboutItem = Client.About.FirstOrDefault();
			if (aboutItem == null)
			{
				aboutItem = new About();
				Client.About.Add(aboutItem);
			}
			else
			{
				Client.Entry<About>(aboutItem).State = EntityState.Modified;
			}

			aboutItem.LonDesc = ChangeValue(aboutItem.LonDesc, updatedAboutItem.LonDesc);
			aboutItem.ShortDesc = ChangeValue(aboutItem.ShortDesc, updatedAboutItem.ShortDesc);
			aboutItem.Email = ChangeValue(aboutItem.Email, updatedAboutItem.Email);
			aboutItem.JobPosition = ChangeValue(aboutItem.JobPosition, updatedAboutItem.JobPosition);
			aboutItem.LinkedInLink = ChangeValue(aboutItem.LinkedInLink, updatedAboutItem.LinkedInLink);
			aboutItem.MainTitle = ChangeValue(aboutItem.MainTitle, updatedAboutItem.MainTitle);

			if (IsChanged)
				Client.SaveChanges();
		}

		public AboutBasicDTO Get()
		{
			var aboutItem = Client.About.FirstOrDefault();
			if (aboutItem == null)
				return new About().ToAboutDTO();

			return aboutItem.ToAboutDTO();
		}

		private string ChangeValue(string oldValue, string newValue)
		{
			if (string.IsNullOrWhiteSpace(oldValue) || newValue != oldValue)
			{
				IsChanged = true;
				return newValue;
			}

			return oldValue;
		}

		public void ChangeCVFile(FileDTO fileDTO)
		{
			throw new NotImplementedException();
		}

		public void ChangeCVAvatar(FileDTO fileDTO)
		{
			throw new NotImplementedException();
		}
	}
}
