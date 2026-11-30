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
            builder.Services.AddSingleton<IAsesoriaService, MockAsesoriaService>();
            builder.Services.AddTransient<AsesoriasViewModel>();
            // ViewModels
            builder.Services.AddTransient<UserViewModel>();

            // Vistas
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<SignInView>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<Main>();
            builder.Services.AddTransient<MisAsesoriasView>(); // (Las crearás después)
            builder.Services.AddTransient<AgendaView>(); // (Las crearás después)

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
