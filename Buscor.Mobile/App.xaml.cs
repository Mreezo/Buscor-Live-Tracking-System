using Buscor.Mobile.Views;

namespace Buscor.Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
#if DEBUG
            return new Window(
                new NavigationPage(new DriverDashboardPage()));
#else
            return new Window(new AppShell());
#endif
        }
    }
}