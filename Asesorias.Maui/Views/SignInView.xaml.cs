using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class SignInView : ContentPage
{
	public SignInView(UserViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}