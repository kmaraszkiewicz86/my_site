using Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace kmaraszkiewicz.Database.Utils
{
	public static class FileUtils
	{
		public class MySiteFileException : Exception
		{
			public MySiteFileException(string message)
				: this(message, null)
			{

			}

			public MySiteFileException(string message, Exception innerException)
				: base(message, innerException)
			{

			}
		}

		public class SavedFile
		{
			public string Name { get; set; }
			public string Type { get; set; }
			public int ContentLength { get; set; }
			public string FilePath { get; set; }
		}

		public static SavedFile SaveToDisk(this HttpPostedFileBase httpPostedFileBase, string destinationPath,
			string name, Func<SavedFile, string> isValid = null)
		{
			if (httpPostedFileBase != null && httpPostedFileBase.ContentLength > 0)
			{
				var savedFile = new SavedFile()
				{
					ContentLength = httpPostedFileBase.ContentLength,
					FilePath = Path.Combine(destinationPath, name),
					Type = Path.GetExtension(httpPostedFileBase.FileName),
					Name = name
				};

				if (isValid != null)
				{
					var errorMessage = isValid(savedFile);

					if (!string.IsNullOrWhiteSpace(errorMessage))
					{
						throw new MySiteFileException(errorMessage);
					}
				}

				httpPostedFileBase.SaveAs(savedFile.FilePath);

				return savedFile;
			}

			return null;
		}
	}
}
