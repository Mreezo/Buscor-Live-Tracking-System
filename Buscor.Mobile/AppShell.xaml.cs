using Buscor.Mobile.Views;


namespace Buscor.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

           Routing.RegisterRoute(
           nameof(SignInPage),
           typeof(SignInPage));
        }
    }
}
