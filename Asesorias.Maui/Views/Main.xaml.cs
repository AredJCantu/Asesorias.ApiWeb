namespace Asesorias.Maui.Views;

public partial class Main : ContentPage
{
	public Main()
	{
		InitializeComponent();
	}
    // --- Lógica del menú del Emoji ---
    private void OnEmojiTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = !MenuOverlay.IsVisible;
    }

    private void OnOverlayTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    // --- Lógica del Modal de Detalle ---

    // Se ejecuta al tocar la tarjeta de la asesoría
    private void OnCardTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = true;
    }

    // Se ejecuta al tocar el fondo oscuro semitransparente
    private void OnModalBackgroundTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = false;
    }
}