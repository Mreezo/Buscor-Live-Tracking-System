namespace Buscor.Mobile.Views;

public partial class GetStartedPage : ContentPage
{
    public GetStartedPage()
    {
        InitializeComponent();
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignInPage));
    }
}