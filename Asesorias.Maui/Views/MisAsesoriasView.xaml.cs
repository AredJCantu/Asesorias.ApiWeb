using Asesorias.Maui.ViewModels;
namespace Asesorias.Maui.Views;

public partial class MisAsesoriasView : ContentPage
{
    private readonly AsesoriasViewModel _vm;
    public MisAsesoriasView(AsesoriasViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadMisAsesorias();
    }
}