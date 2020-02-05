using System;
using System.Security.Cryptography;
using System.Web;

namespace Common.Utils
{

	/// <summary>
	/// The RandomOAuthStateGenerator.
	/// </summary>
	public static class RandomOAuthStateGenerator
	{
		private static RandomNumberGenerator _random = new RNGCryptoServiceProvider();

		/// <summary>
		/// Generates the hashed string in bits using <see cref="RNGCryptoServiceProvider"/>
		/// </summary>
		/// <param name="strengthInBits">The strength in bits.</param>
		/// <returns>The string containing the encoded token if the byte array length is greater than
		/// one; otherwise, an empty string (""). </returns>
		/// <exception cref="System.ArgumentException">strengthInBits must be evenly divisible by 8. - strengthInBits</exception>
		public static string Generate(int strengthInBits)
		{
			const int bitsPerByte = 8;

			if (strengthInBits % bitsPerByte != 0)
			{
				throw new ArgumentException("strengthInBits must be evenly divisible by 8.", "strengthInBits");
			}

			int strengthInBytes = strengthInBits / bitsPerByte;

			byte[] data = new byte[strengthInBytes];
			_random.GetBytes(data);
			return HttpServerUtility.UrlTokenEncode(data);
		}
	}
}
