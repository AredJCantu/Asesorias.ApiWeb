using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class MisAsesoriasView : ContentPage
{
    private readonly MisAsesoriasViewModel _vm;

    public MisAsesoriasView(MisAsesoriasViewModel vm)
	{
		InitializeComponent();
        this._vm = vm;
        BindingContext=vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadData(); // Recarga cada que entras a la vista
    }
}