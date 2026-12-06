using Asesorias.Maui.ViewModels;
namespace Asesorias.Maui.Views;

public partial class AgendaView : ContentPage
{
    private readonly AsesoriasViewModel _vm;
    public AgendaView(AsesoriasViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.AsesoriaSeleccionada = new();
        _vm.IsModalVisible = false;
        _vm.IsMenuVisible = false;
        await _vm.LoadAgenda();
        
    }
}