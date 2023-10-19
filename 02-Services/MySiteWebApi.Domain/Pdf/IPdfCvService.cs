using System.Threading.Tasks;

namespace MySiteWebApi.Services.Interfaces
{
    public interface IPdfCvService
    {
        Task<byte[]> CreatePdfAsync();
    }
}