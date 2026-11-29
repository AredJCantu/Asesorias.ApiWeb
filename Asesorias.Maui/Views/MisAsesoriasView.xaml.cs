namespace Asesorias.Maui.Views;

public partial class MisAsesoriasView : ContentPage
{
	public MisAsesoriasView()
	{
		InitializeComponent();
	}
    // 1. Interactividad del menú del Emoji
    private void OnEmojiTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = !MenuOverlay.IsVisible;
    }

    private void OnOverlayTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    // 2 & 3. Interactividad del Modal de Detalle
    private void OnCardTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = true;
    }

    private void OnModalBackgroundTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = false;
    }
}