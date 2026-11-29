using Asesorias.Maui.Services;
using Asesorias.Maui.ViewModels;
using Asesorias.Maui.Views;
using Microsoft.Extensions.Logging;

namespace Asesorias.Maui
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

            // Servicios
            builder.Services.AddSingleton<IAuthService, MockAuthService>();
            // ViewModels
            builder.Services.AddTransient<UserViewModel>();

            // Vistas
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<SignInView>();
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
