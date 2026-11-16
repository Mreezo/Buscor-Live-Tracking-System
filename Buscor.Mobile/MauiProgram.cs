using Microsoft.Extensions.Logging;
using Buscor.Mobile.Services;
using Buscor.Mobile.Views;

namespace Buscor.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder

                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<AuthenticationService>();
            builder.Services.AddTransient<SignInPage>();

#if DEBUG     
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
