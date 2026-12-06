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
        _vm.IsModalVisible = false;
        _vm.IsMenuVisible = false;
        _vm.AsesoriaSeleccionada = new();
       
            await _vm.LoadData();
        
    }
}