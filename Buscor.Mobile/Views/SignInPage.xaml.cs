
using Buscor.Mobile.Services;
using Microsoft.Identity.Client;

namespace Buscor.Mobile.Views;

public partial class SignInPage : ContentPage
{
    private readonly AuthenticationService _authenticationService;
    private readonly DriverApiService _driverApiService;
    private readonly TripApiService _tripApiService;

    public SignInPage(
        AuthenticationService authenticationService,
        DriverApiService driverApiService,
        TripApiService tripApiService)
    {
        InitializeComponent();

        _authenticationService = authenticationService;
        _driverApiService = driverApiService;
        _tripApiService = tripApiService;
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Sign in through Microsoft Entra ID
            var result = await _authenticationService.SignInAsync();

            await DisplayAlertAsync(
                "Login Successful",
                $"Welcome, {result.Account.Username}!",
                "OK");

            // 2. Verify the driver through DriverApiService
            using var driverResponse =
                await _driverApiService.GetMyDriverProfileAsync(
                    result.AccessToken);

            await DisplayAlertAsync(
                "Driver Verification",
                $"Status Code: {(int)driverResponse.StatusCode} " +
                $"{driverResponse.StatusCode}",
                "OK");

            // 3. Stop if driver verification fails
            if (!driverResponse.IsSuccessStatusCode)
            {
                return;
            }

            // 4. Temporary trip ID for testing
            var tripId = Guid.Parse(
                "00000000-0000-0000-0000-000000000001");

            // 5. Retrieve the trip through TripApiService
            using var tripResponse =
                await _tripApiService.GetTripAsync(
                    tripId,
                    result.AccessToken);

            await DisplayAlertAsync(
                "Trip API Response",
                $"Status Code: {(int)tripResponse.StatusCode} " +
                $"{tripResponse.StatusCode}",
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