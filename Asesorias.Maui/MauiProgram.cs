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
            builder.Services.AddSingleton<ISessionService, SessionService>();
            builder.Services.AddSingleton<IAsesoriaService, MockAsesoriaService>();
            builder.Services.AddSingleton<IAuthService, MockAuthService>();
            builder.Services.AddSingleton<AppShell>();

            // ViewModels
            builder.Services.AddTransient<UserViewModel>();
            builder.Services.AddTransient<AsesoriasViewModel>();
            builder.Services.AddTransient<MisAsesoriasViewModel>();
            builder.Services.AddTransient<AgregarEditarAsesoriaViewModel>();

            // Vistas
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<AgendaView>();
            builder.Services.AddTransient<SignInView>();
            builder.Services.AddTransient<Main>();
            builder.Services.AddTransient<MisAsesoriasView>();
            builder.Services.AddTransient<AgregarEditarAsesoriaView>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
