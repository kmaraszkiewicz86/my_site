using kmaraszkiewicz.webapi.Exceptions;
using Localization;

namespace kmaraszkiewicz.webapi.Utils
{
	/// <summary>
	/// String extenstion helper
	/// </summary>
	public static class StringUtils
	{
		/// <summary>
		/// Checks if string is null or white space.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <exception cref="BadRequestException">When <paramref name="parameterName"/> is null or white space.</exception>
		public static void CheckIfStringIsNullOrWhiteSpace(this string value, string parameterName)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new BadRequestException(string.Format(LocalizationResource.RequiredErrorMessage, parameterName));
			}
		}
	}
}