using Asesorias.Maui.Views;

namespace Asesorias.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell(LoginView loginView)
        {
            InitializeComponent();
            MainShellContent.Content = loginView;

            // Registrar rutas
            Routing.RegisterRoute(nameof(LoginView), typeof(LoginView));
            Routing.RegisterRoute("register", typeof(SignInView));
            Routing.RegisterRoute("misasesorias", typeof(MisAsesoriasView));
            Routing.RegisterRoute("agenda", typeof(AgendaView));
            Routing.RegisterRoute("agregareditar", typeof(AgregarEditarAsesoriaView)); // <-- Nueva
        }
    }
}
