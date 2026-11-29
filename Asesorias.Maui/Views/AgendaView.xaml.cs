namespace Asesorias.Maui.Views;

public partial class AgendaView : ContentPage
{
	public AgendaView()
	{
		InitializeComponent();
	}
    // Interactividad del Emoji
    private void OnEmojiTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = !MenuOverlay.IsVisible;
    }

    private void OnOverlayTapped(object sender, TappedEventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    // Interactividad del Modal
    private void OnCardTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = true;
    }

    private void OnModalBackgroundTapped(object sender, TappedEventArgs e)
    {
        ModalOverlay.IsVisible = false;
    }
}