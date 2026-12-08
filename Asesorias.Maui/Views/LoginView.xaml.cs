using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class LoginView : ContentPage
{
    private readonly UserViewModel _vm;
    private bool _isFirstLoad = true;
    public LoginView(UserViewModel vm)
	{
		InitializeComponent();
		BindingContext=vm;
        _vm = vm;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Solo validamos la sesión la primera vez que se abre la app
        if (_isFirstLoad)
        {
            _isFirstLoad = false;
            await _vm.CheckConnected();
        }
    }
}