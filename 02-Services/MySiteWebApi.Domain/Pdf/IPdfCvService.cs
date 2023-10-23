using System.Threading.Tasks;

namespace MySiteWebApi.Domain.Pdf
{
	public interface IPdfCvService
	{
		Task<byte[]> CreatePdfAsync();
	}
}