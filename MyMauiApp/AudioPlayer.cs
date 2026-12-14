using NAudio.Midi;
using NAudio.Mixer;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace MyMauiApp;

public class AudioPlayer
{

    private WaveOut output;
    private MixingSampleProvider mixer;
    private List<AudioFileReader> activeReaders = new();
    private Dictionary<TheTrackler, VolumeSampleProvider> volumeControls = new();   
    public enum PlaybackState
    {
        Stopped,
        Playing,
        Paused
    }
    private PlaybackState state = PlaybackState.Stopped;

    public AudioPlayer() {
    
    }
    public async Task Play(List<TheTrackler> tracks) 
    {
        //if we are just resuming, we dont want to restart tracks for no reason.
        if(state == PlaybackState.Paused)
        {
            Resume();
            return;
        }
        //stop playback first
        if(output != null)
        {
            output.Stop();
            output.Dispose();
        }

        //clear out old readers to make way for new set of tracks 
        foreach (var reader in activeReaders)
        {
            reader.Dispose();
        }

        activeReaders.Clear();


        // first, build the mixer (required to do it every time it plays, otherwise we lose added tracks)
         mixer = new MixingSampleProvider(
            WaveFormat.CreateIeeeFloatWaveFormat(44100, 2)
        );

        mixer.ReadFully = true;
        
        foreach(var track in tracks) // initializes all tracks, and adds in the volume as well
        {
            var reader = new AudioFileReader(track.FilePath);

            var volumeProvider = new VolumeSampleProvider(reader);
            volumeProvider.Volume = track.Volume;

            activeReaders.Add(reader);
            volumeControls[track] = volumeProvider;

            mixer.AddMixerInput(volumeProvider);
        }

        output = new WaveOut();
        output.Init(mixer);

        output.Play();
        state = PlaybackState.Playing;
    }

    public void Stop()
    {
        if(output != null)
        {
            output.Stop();
            state = PlaybackState.Stopped;
        }

        foreach (var reader in activeReaders)
        {
            reader.Position = 0;
        }
    }

    public void Pause()
    {
        if(output != null)
        {
            output.Pause();
            state = PlaybackState.Paused;
        }
  

    }

    public void Resume()
    {
        if(output != null)
        {
            output.Play();
            state = PlaybackState.Playing;
        }
    }

    public void SetVolume(TheTrackler track, float volume)
    {
        if(volumeControls.TryGetValue(track, out var provider))
        {
            provider.Volume = volume;
        }

        track.Volume = volume;
    }

    public void Record()
    {
        
    }
}