using System.Security.Cryptography;
using System.Text;

namespace Common.Utils
{
	public static class StringHelper
	{
		public static string ToSha1(this string value)
		{
			HashAlgorithm algorithm = SHA1.Create();

			StringBuilder sb = new StringBuilder();
			foreach (byte b in algorithm.ComputeHash(Encoding.UTF8.GetBytes(value)))
				sb.Append(b.ToString("x2"));

			return sb.ToString();
		}
	}
}
