using Asesorias.Maui.ViewModels;

namespace Asesorias.Maui.Views;

public partial class AgregarEditarAsesoriaView : ContentPage
{
	public AgregarEditarAsesoriaView(AgregarEditarAsesoriaViewModel vm)
	{
		InitializeComponent();
        Vm = vm;
        BindingContext = vm;
    }

    public AgregarEditarAsesoriaViewModel Vm { get; }
}