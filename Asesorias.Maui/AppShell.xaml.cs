using Asesorias.Maui.Views;

namespace Asesorias.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell(LoginView loginView)
        {
            InitializeComponent();
            MainShellContent.Content = loginView;

            Routing.RegisterRoute(nameof(LoginView), typeof(LoginView));
            Routing.RegisterRoute("register", typeof(SignInView));
        }
    }
}
