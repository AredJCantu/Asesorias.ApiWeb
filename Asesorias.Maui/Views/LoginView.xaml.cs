using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class LoginView : ContentPage
{
	public LoginView(UserViewModel vm)
	{
		InitializeComponent();
		BindingContext=vm;
	}
}