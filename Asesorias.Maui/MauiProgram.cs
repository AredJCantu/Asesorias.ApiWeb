using Asesorias.Maui.Helpers;
using Asesorias.Maui.Services;
using Asesorias.Maui.ViewModels;
using Asesorias.Maui.Views;
using AsesoriasCore.Validators;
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

            builder.Services.AddHttpClient(ApiConfig.HttpClientName, client =>
            {
                client.BaseAddress = new Uri(ApiConfig.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
            });     

            // Servicios
            builder.Services.AddSingleton<AsesoriaService>();
            builder.Services.AddSingleton<InscripcionesService>();
            builder.Services.AddSingleton<UsersService>();

            // ViewModels
            builder.Services.AddSingleton<UserViewModel>();
            builder.Services.AddSingleton<AsesoriasViewModel>();    

            // Vistas
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<SignInView>();
            builder.Services.AddTransient<Main>();
            builder.Services.AddTransient<MisAsesoriasView>();
            builder.Services.AddTransient<AgendaView>();
            builder.Services.AddTransient<AppShell>();
            builder.Services.AddTransient<AgregarEditarAsesoriaView>();

            //Validators
            builder.Services.AddTransient<LoginValidator>();
            builder.Services.AddTransient<RegistroValidator>();
            builder.Services.AddTransient<CreateEditAsesoriaValidator>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
