using Asesorias.Maui.ViewModels;
namespace Asesorias.Maui.Views;

public partial class AgregarEditarAsesoriaView : ContentPage
{
    public AgregarEditarAsesoriaView(AsesoriasViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}