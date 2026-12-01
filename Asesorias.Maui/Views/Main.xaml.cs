
using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class Main : ContentPage
{
    private readonly AsesoriasViewModel vm;

    public Main(AsesoriasViewModel vm)
	{
		InitializeComponent();
        this.vm = vm;
        BindingContext = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Cargar las asesorías cada vez que entramos a la vista
        await vm.LoadData();
    }

}