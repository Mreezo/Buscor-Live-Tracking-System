
using Buscor.Mobile.Services;
using Microsoft.Identity.Client;

namespace Buscor.Mobile.Views;

public partial class SignInPage : ContentPage
{
    private readonly AuthenticationService _authenticationService;

    public SignInPage(AuthenticationService authenticationService)
    {
        InitializeComponent();

        _authenticationService = authenticationService;
    }

    private async void OnSignInClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            var result =
                await _authenticationService.SignInAsync();

            await DisplayAlertAsync(
                "Login Successful",
                $"Welcome, {result.Account.Username}!",
                "OK");
        }
        catch (MsalClientException ex)
        {
            await DisplayAlertAsync(
                "Sign-in Error",
                ex.Message,
                "OK");
        }
        catch (MsalServiceException ex)
        {
            await DisplayAlertAsync(
                "Authentication Error",
                ex.Message,
                "OK");
        }
    }
}