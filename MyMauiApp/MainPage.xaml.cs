using System.Diagnostics.CodeAnalysis;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using NAudio.CoreAudioApi;
using System.Diagnostics;
namespace MyMauiApp;

public partial class MainPage : ContentPage
{
    private TheTrackTrackler tracklerManager = new TheTrackTrackler();
    private TheTrackler testTrack = new();
	public MainPage()
	{
		InitializeComponent();

        testTrack.Name = "track1";
        testTrack.Audio = new NAudio.Wave.AudioFileReader("testOne.wav");
	}

    //MENU BAR EVENTS

    private void OnFileTapped(object? sender, EventArgs e)
    {
        FileMenu.IsVisible = !FileMenu.IsVisible;
    }
    //FILE DROPDOWN EVENTS

    private async void OnOpenTapped(object? sender, EventArgs e)
    {
        var result = await FilePicker.Default.PickAsync(
            new PickOptions
            {
                PickerTitle = "Select Audio File (.wav, .mp3)"
            }
        );

        if(result == null)
        {
            return;
        }

        TheTrackler track = new TheTrackler
        {
          Name = Path.GetFileNameWithoutExtension(result.FileName),
          Audio = new NAudio.Wave.AudioFileReader(result.FullPath),
          FilePath = result.FullPath
        };

        tracklerManager.Tracks.Add(track);
        var card = CreateTrackCard(track);
		TracksLayout.Children.Insert(TracksLayout.Children.Count - 1, card);
    }

    private void OnEditTapped(object? sender, EventArgs e)
    {
        EditMenu.IsVisible = !EditMenu.IsVisible;
    }

    private void OnModeTapped(object? sender, EventArgs e)
    {
        ModeMenu.IsVisible = !ModeMenu.IsVisible;
    }

    private void OnEffectsTapped(object? sender, EventArgs e)
    {
        EffectsMenu.IsVisible = !EffectsMenu.IsVisible;
    }


    //OTHER EVENTS(add input, record , stop , play etc)

	private void OnAddInputClicked(object? sender, EventArgs e)
	{
        tracklerManager.addTrackler($"Input {tracklerManager.Tracks.Count + 1}");

        var track = tracklerManager.Tracks.Last();

        var card = CreateTrackCard(track);

		TracksLayout.Children.Insert(TracksLayout.Children.Count - 1, card);

	}

    private AudioPlayer audioPlayer = new AudioPlayer();

    //BUTTONS ABOVE WAV FORM
    private async void OnPlayClicked(object? sender, EventArgs e)
    {
        //await DisplayAlert("Debug","Play Clicked","OK");
        audioPlayer.Play(tracklerManager.Tracks);
    }

    private async void OnStopClicked(object? sender, EventArgs e)
    {
        audioPlayer.Stop();
    }

    private async void OnPauseClicked(object? sender, EventArgs e)
    {
        audioPlayer.Pause();
    }

    //CARD STUFF BELOW HERE


	private Border CreateTrackCard(TheTrackler track)
	{
		var label = new Label
        {
          Text = track.Name,
          TextColor = Colors.White,
          HorizontalOptions = LayoutOptions.Center,  
        };
        
        var settingsButton = new Button
        {
            Text = "Settings",
            BackgroundColor = Color.FromArgb("#497c80"),
        };

        var slider = new Slider
        {
            Minimum = 0,
            Maximum = 100,
            Value = track.Volume * 100
        };
        slider.BindingContext = track;
        slider.ValueChanged += OnVolumeChanged;


        var layout = new VerticalStackLayout
        {
            Children =
            {
                label,
                settingsButton,
                slider
            }
        };

        var border = new Border
        {
            WidthRequest = 150,
            HeightRequest = 220,
            BackgroundColor = Color.FromArgb("#294345"),
            Stroke = Color.FromArgb("#444444"),
            StrokeThickness = 1,
            Padding = 10,
            Margin = 5,
            Content = layout
        };
        return border;
	}

    private void OnVolumeChanged(object? sender, ValueChangedEventArgs e)
    {
        if(sender is Slider slider && slider.BindingContext is TheTrackler track)
        {
            audioPlayer.SetVolume(track, (float)e.NewValue / 100f);
        }
    }
}
