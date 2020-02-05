using kmaraszkiewicz.webapi.Exceptions;

namespace kmaraszkiewicz.webapi.Utils
{
	/// <summary>
	/// Object helper class.
	/// </summary>
	public static class ObjectUtils
	{
		/// <summary>
		/// Ifs the null throw exception.
		/// </summary>
		/// <param name="obj">The object.</param>
		/// <param name="errorMessage">The error message.</param>
		/// <exception cref="NotFoundException"></exception>
		public static void IfNullThrowException(this object obj, string errorMessage)
		{
			if (obj == null)
				throw new BadRequestException(errorMessage);
		}
	}
}