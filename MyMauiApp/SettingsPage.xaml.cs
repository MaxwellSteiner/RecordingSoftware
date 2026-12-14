namespace MyMauiApp;

public partial class SettingsPage : ContentPage
{
    private TheTrackler track;

    public SettingsPage(TheTrackler track)
    {
        InitializeComponent();

        this.track=track;

        TrackNameLabel.Text = track.Name;
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}