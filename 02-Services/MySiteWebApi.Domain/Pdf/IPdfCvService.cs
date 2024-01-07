using System.Threading.Tasks;
using MySiteWebApi.Domain.Enums;

namespace MySiteWebApi.Domain.Pdf
{
	public interface IPdfCvService
	{
		Task<byte[]> CreatePdfAsync(ApplicationLanguageType type = ApplicationLanguageType.PL);
	}
}