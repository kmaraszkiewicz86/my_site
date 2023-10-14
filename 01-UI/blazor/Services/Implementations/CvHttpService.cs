using FluentResults;

namespace MySiteBlazorUI.Services.Implementations
{
    public class CvHttpService : BaseService, ICvHttpService
    {
        public CvHttpService(HttpClient httpClient) : base(httpClient)
        {
        }

        protected override string ControllerApiUrl => "api/Cv";

        public async Task<Result<byte[]>> GetAsync()
        {
            HttpResponseMessage responseMessage = await _httpClient.GetAsync(ControllerApiUrl);

            if (!responseMessage.IsSuccessStatusCode)
                return Result.Fail("Something wrong while trying to generate pdf file");

            using (var stream = await responseMessage.Content.ReadAsStreamAsync())
            using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                return Result.Ok(ms.ToArray());
            }
        }
    }
}
