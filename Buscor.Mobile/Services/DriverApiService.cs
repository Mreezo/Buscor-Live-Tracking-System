
using System.Net.Http.Headers;

namespace Buscor.Mobile.Services;

public class DriverApiService
{
    private readonly HttpClient _httpClient;

    public DriverApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> GetMyDriverProfileAsync(
        string accessToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/drivers/me");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        return await _httpClient.SendAsync(request);
    }
}
