
using System.Net.Http.Headers;

namespace Buscor.Mobile.Services;

public class TripApiService
{
    private readonly HttpClient _httpClient;

    public TripApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> GetTripAsync(
        Guid tripId,
        string accessToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/trips/{tripId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        return await _httpClient.SendAsync(request);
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
