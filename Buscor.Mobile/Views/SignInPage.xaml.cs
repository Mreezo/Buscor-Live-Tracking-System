
using Buscor.Mobile.Services;
using Microsoft.Identity.Client;

namespace Buscor.Mobile.Views;

public partial class SignInPage : ContentPage
{
    private readonly AuthenticationService _authenticationService;
    private readonly TripApiService _tripApiService;

    public SignInPage(
        AuthenticationService authenticationService,
        TripApiService tripApiService)
    {
        InitializeComponent();

        _authenticationService = authenticationService;
        _tripApiService = tripApiService;
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Sign in using Microsoft Entra ID
            var result = await _authenticationService.SignInAsync();

            await DisplayAlertAsync(
                "Login Successful",
                $"Welcome, {result.Account.Username}!",
                "OK");

            // 2. Use a temporary trip ID for testing
            var tripId = Guid.Parse(
                "00000000-0000-0000-0000-000000000001");

            // 3. Send the access token to Buscor.API
            using var response = await _tripApiService.GetTripAsync(
                tripId,
                result.AccessToken);

            // 4. Display the response from Buscor.API
            await DisplayAlertAsync(
                "Buscor API Response",
                $"Status Code: {(int)response.StatusCode} " +
                $"{response.StatusCode}",
                "OK");
        }
        catch (MsalException ex)
        {
            await DisplayAlertAsync(
                "Authentication Error",
                ex.Message,
                "OK");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "API Connection Error",
                ex.Message,
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Unexpected Error",
                ex.Message,
                "OK");
        }
    }
}