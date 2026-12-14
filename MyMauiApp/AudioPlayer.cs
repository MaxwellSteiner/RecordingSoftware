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
    private WaveInEvent? monitorInput;//for looping
    public enum PlaybackState
    {
        Stopped,
        Playing,
        Paused
    }
    private PlaybackState state = PlaybackState.Stopped;

    public double CurrentPosition
    {
        get
        {
            if(activeReaders.Count == 0)
                return 0;

            return activeReaders[0].CurrentTime.TotalSeconds;
        }
    }

    public double CurrentLength
    {
        get
        {
            if(activeReaders.Count == 0)
                return 0;

            return activeReaders[0].TotalTime.TotalSeconds;
        }
    }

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
        volumeControls.Clear();

        // first, build the mixer (required to do it every time it plays, otherwise we lose added tracks)
         mixer = new MixingSampleProvider(
            WaveFormat.CreateIeeeFloatWaveFormat(44100, 2)
        );

        mixer.ReadFully = true;
        
        foreach(var track in tracks) // initializes all tracks, and adds in the volume as well
        {
            if(string.IsNullOrEmpty(track.FilePath))
            {
                continue;
            }

            var reader = new AudioFileReader(track.FilePath);

            ISampleProvider provider = reader;

            if(reader.WaveFormat.Channels == 1)
            {
                provider = new MonoToStereoSampleProvider(provider);
            }

            var volumeProvider = new VolumeSampleProvider(provider);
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


    //BASIC COMMANDS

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


    //LOOPING



    public void StartMonitoring() //for looping
    {
        if(mixer == null) return;
        monitorInput = new WaveInEvent();

        var micProvider = new WaveInProvider(monitorInput);

        mixer.AddMixerInput(
            micProvider.ToSampleProvider()
        );

        monitorInput.StartRecording();
    }

    public void StopMonitoring() //for looping
    {
        if(monitorInput != null)
        {
            monitorInput.StopRecording();
            monitorInput.Dispose();
            monitorInput = null;
        }
    }


    //OTHER SETTINGS



    public void SetVolume(TheTrackler track, float volume)
    {
        if(volumeControls.TryGetValue(track, out var provider))
        {
            provider.Volume = volume;
        }

        track.Volume = volume;
    }

    public void RemoveTrack(TheTrackler track)
    {
        if(volumeControls.TryGetValue(track, out var provider))
        {
            provider.Volume = 0;
            volumeControls.Remove(track);
        }
    }

    public void Export(List<TheTrackler> tracks, string filePath)
    {
        var mixer = new MixingSampleProvider
        (
            WaveFormat.CreateIeeeFloatWaveFormat(44100, 2)
        );

        mixer.ReadFully = false;

        foreach(var track in tracks)
        {
            if(string.IsNullOrEmpty(track.FilePath))
            {
                continue;
            }

            var reader = new AudioFileReader(track.FilePath);

            ISampleProvider provider = reader;

            if(reader.WaveFormat.Channels == 1)
            {
                provider = new MonoToStereoSampleProvider(provider);
            }

            var volumeProvider = new VolumeSampleProvider(provider);
            volumeProvider.Volume = track.Volume;

            mixer.AddMixerInput(volumeProvider);
        }

        WaveFileWriter.CreateWaveFile16(
            filePath,
            mixer
        );
    }
}