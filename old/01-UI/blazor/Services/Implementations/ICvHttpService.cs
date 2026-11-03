using FluentResults;

namespace MySiteBlazorUI.Services.Implementations
{
    public interface ICvHttpService
    {
        Task<Result<byte[]>> GetAsync();
    }
}