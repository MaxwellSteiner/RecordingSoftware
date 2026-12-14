using System.Diagnostics.CodeAnalysis;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using NAudio.CoreAudioApi;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Dynamic;
using NAudio.Wave;
using System.Reflection.Emit;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
namespace MyMauiApp;

public partial class MainPage : ContentPage
{
    private TheTrackTrackler tracklerManager = new TheTrackTrackler();
    private TheTrackler testTrack = new();
    private List<string> AudioInputs = new();
    private Dictionary<TheTrackler, Microsoft.Maui.Controls.Label> trackLabels = new();
    private Dictionary<TheTrackler, Border> trackBorders = new();
    private Dictionary<TheTrackler, WaveformView> trackWaveforms = new();
    private System.Timers.Timer waveformTimer;
    private string? currentProjectPath;
	public MainPage()
	{
		InitializeComponent();

        recordingEngine.RecordingFinished += OnRecordingFinished; // set up finished recording event
        
        waveformTimer = new System.Timers.Timer(50); // set up waveform timer (for the playhead)

        waveformTimer.Elapsed += (s,e) =>
        {
            double position = audioPlayer.CurrentPosition;
            double length = audioPlayer.CurrentLength;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                MainWaveform.UpdatePlayhead(
                    audioPlayer.CurrentPosition,
                    audioPlayer.CurrentLength
                );

                TimeLabel.Text =
                    TimeSpan.FromSeconds(position)
                    .ToString(@"hh\:mm\:ss");
            });
        };

        waveformTimer.Start();
	}



    //MENU BAR EVENTS



    private void OnFileTapped(object? sender, EventArgs e)
    {
        FileMenu.IsVisible = !FileMenu.IsVisible;
    }


    //FILE DROPDOWN EVENTS

    private async void OnImportTapped(object? sender, EventArgs e)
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

    private void OnNewTapped(object? sender, EventArgs e)
    {
        ClearProject();
    }

    private void ClearProject()
    {
        FileMenu.IsVisible = false;

        audioPlayer.Stop();

        foreach(var track in trackBorders.Values) {
            TracksLayout.Children.Remove(track);
        }

        trackBorders.Clear();
        trackLabels.Clear();
        selectedTrack = null;
    }

    private async void OnOpenTapped(object? sender, EventArgs e)
    {
        ClearProject();

        string path = Path.Combine(
            Microsoft.Maui.Storage.FileSystem.AppDataDirectory,
            "Project.json"
        );

        if(!File.Exists(path))
        {
            await DisplayAlert(
                "No Project",
                "No saved projects found",
                "OK"
            );
            return;
        }

        string json = File.ReadAllText(path);

        ProjectData? project = System.Text.Json.JsonSerializer.Deserialize<ProjectData>(json);

        if(project == null)
        {
            return;
        }

        foreach(var data in project.Tracks)
        {
            TheTrackler track = new()
            {
                Name = data.Name,
                FilePath = data.FilePath,
                Volume = data.Volume,
                InputDevice = data.InputDevice,
                Audio = new AudioFileReader(data.FilePath)
            };

            tracklerManager.Tracks.Add(track);

            var card = CreateTrackCard(track);

            TracksLayout.Children.Insert(
                TracksLayout.Children.Count - 1,
                card
            );
        }
        currentProjectPath = path;
    }

    private void OnSaveTapped(object? sender, EventArgs e)
    {
        FileMenu.IsVisible = false;

        if(currentProjectPath == null)
        {
            OnSaveAsTapped(sender, e);
            return;
        }

        SaveProject(currentProjectPath);
    }

   private async void OnSaveAsTapped(object? sender, EventArgs e)
    {
        string path = Path.Combine(
            Microsoft.Maui.Storage.FileSystem.AppDataDirectory,
            "project.json"
        );

        currentProjectPath = path;

        SaveProject(path);

        await DisplayAlert(
            "Saved",
            path,
            "OK"
        );
    }

    private void SaveProject(string path)
    {
        ProjectData project = new();

        foreach(var track in tracklerManager.Tracks)
        {
            project.Tracks.Add(new TrackData
            {
               Name = track.Name,
               FilePath = track.FilePath,
               Volume = track.Volume,
               InputDevice = track.InputDevice 
            });
        }

        string json = System.Text.Json.JsonSerializer.Serialize(project);
        
        File.WriteAllText(
            path,
            json
        );
    }

    private async void OnExportTapped(object? sender, EventArgs e)
    {
        FileMenu.IsVisible = false;

        string path = Path.Combine(
            Microsoft.Maui.Storage.FileSystem.AppDataDirectory,
            "export.wav"
        );

        await DisplayAlert("Export", "Starting export...", "OK");

        audioPlayer.Export(tracklerManager.Tracks, path);

        await DisplayAlert("Export", "Finished export!", "OK");


         await DisplayAlert(
            "Export Complete",
            path,
            "OK"
        );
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

    //BUTTONS ABOVE WAV FORM

    private async void OnRecordClicked(object? sender, EventArgs e)
    {
        // await DisplayAlert("Debug", "Record button clicked", "OK");
        if(selectedTrack == null)
        {
            DisplayAlert(
                "No Track Selected",
                "Create and select a track first.",
                "OK"
            );
            return;
        }

        Directory.CreateDirectory("Recorded");

        string filename = $"{selectedTrack.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.wav";

        string path = Path.Combine(
            "Recorded",
            filename
        );

        audioPlayer.Play(tracklerManager.Tracks);

        recordingEngine.StartRecording(
            selectedTrack.InputDevice,
            path
        );
    }

    private async void OnRecordingFinished(string filePath)
    {

        if(selectedTrack == null)
        {
            await DisplayAlert("Error", "No selected track", "OK");
            return;
        }

        selectedTrack.FilePath = filePath;

        selectedTrack.Audio = new AudioFileReader(filePath);

        MainWaveform.LoadWave(filePath);
    }
    private async void OnPlayClicked(object? sender, EventArgs e)
    {
        //await DisplayAlert("Debug","Play Clicked","OK");
        audioPlayer.Play(tracklerManager.Tracks);
    }

    private async void OnStopClicked(object? sender, EventArgs e)
    {
        audioPlayer.Stop();

        recordingEngine.StopRecording();
    }

    private async void OnPauseClicked(object? sender, EventArgs e)
    {
        audioPlayer.Pause();
    }




    //CARD STUFF BELOW HERE



	private void OnAddInputClicked(object? sender, EventArgs e)
	{
        tracklerManager.addTrackler($"Input {tracklerManager.Tracks.Count + 1}");

        var track = tracklerManager.Tracks.Last();

        var card = CreateTrackCard(track);

		TracksLayout.Children.Insert(TracksLayout.Children.Count - 1, card);

	}

    private void SelectTrack(TheTrackler track)
    {
        selectedTrack = track;

        foreach(var boarder in trackBorders.Values)
        {
            boarder.Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#444444");
        }

        if(trackBorders.ContainsKey(track))
        {
            trackBorders[track].Stroke =
                Microsoft.Maui.Graphics.Color.FromArgb("#4FC3F7");
        }

        if(!string.IsNullOrEmpty(track.FilePath))
        {
            MainWaveform.LoadWave(track.FilePath);
        }
    }

    private AudioPlayer audioPlayer = new AudioPlayer();
    private RecordingEngine recordingEngine = new RecordingEngine();

    private TheTrackler? selectedTrack; //for the settings menu



    // TRACK CARD CREATION



	private Border CreateTrackCard(TheTrackler track)
	{
		var label = new Microsoft.Maui.Controls.Label
        {
          Text = track.Name,
          TextColor = Colors.White,
          HorizontalOptions = LayoutOptions.Center,  
        };

        trackLabels[track] = label;

        var removeButton = new Button
        {
            Text = "X",
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#8b3a3a"),
        };

        removeButton.Clicked += (sender, e) =>
        {
            audioPlayer.RemoveTrack(track); // removes from player (stops playback)
            
            tracklerManager.Tracks.Remove(track); //removes from track manager

            if(sender is Button button && button.Parent?.Parent is Border border) //locates the border of the sender to remove it 
            {
                TracksLayout.Children.Remove(border); //removes from ui itself 
            }
        };
        
        var settingsButton = new Button
        {
            Text = "Settings",
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#497c80"),
        };

        settingsButton.Clicked += async (sender, e) =>
        {
            selectedTrack = track;

            TrackNameEntry.Text = track.Name;
            
            InputPicker.ItemsSource = GetAudioInputs();

            if(track.InputDevice < InputPicker.Items.Count)
            {
                InputPicker.SelectedIndex = track.InputDevice;
            }

            SettingsPanel.IsVisible = true;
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
                slider,
                removeButton
            }
        };
        

        var border = new Border
        {
            WidthRequest = 150,
            HeightRequest = 220,
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#294345"),
            Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#444444"),
            StrokeThickness = 1,
            Padding = 10,
            Margin = 5,
            Content = layout
        };

        border.GestureRecognizers.Add(
            new TapGestureRecognizer
            {
                Command = new Command(() =>
                {
                    SelectTrack(track);
                })
            }
        );
        trackBorders[track] = border;
        return border;
	}




    // SETTINGS POP UP FOR CARD STUFF



    private void SaveSettings(object sender, EventArgs e)
    {
        if(selectedTrack == null)
        {
            return;
        }

        selectedTrack.Name = TrackNameEntry.Text;

        selectedTrack.InputDevice = InputPicker.SelectedIndex;

        if(trackLabels.ContainsKey(selectedTrack))
        {
            trackLabels[selectedTrack].Text = selectedTrack.Name;
        }

        SettingsPanel.IsVisible = false;
    }

    private void CloseSettings(object sender, EventArgs e)
    {
        SettingsPanel.IsVisible = false;
    }

    private List<string> GetAudioInputs()
    {
        List<string> inputs = new();
        for(int i = 0; i < WaveIn.DeviceCount; i++)
        {
            var device = WaveIn.GetCapabilities(i);
            inputs.Add(device.ProductName);
        }

        return inputs;
    }

    private void OnVolumeChanged(object? sender, ValueChangedEventArgs e)
    {
        if(sender is Slider slider && slider.BindingContext is TheTrackler track)
        {
            audioPlayer.SetVolume(track, (float)e.NewValue / 100f);
        }
    }

    
}
