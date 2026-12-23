namespace Buscor.Mobile.Views; 

public partial class DriverDashboardPage : ContentPage
{
    public DriverDashboardPage()
    {
        InitializeComponent();
    }

    private async void OnStartTripClicked(
        object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new TripConfirmationPage());
    }
}