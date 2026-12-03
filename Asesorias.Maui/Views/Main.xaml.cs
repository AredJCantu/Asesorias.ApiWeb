using Asesorias.Maui.ViewModels;
namespace Asesorias.Maui.Views;

public partial class Main : ContentPage
{
    private readonly AsesoriasViewModel _vm;
    public Main(AsesoriasViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadData();
    }
}