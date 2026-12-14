using NAudio.Midi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace MyMauiApp;

public class TheTrackler //for the different tracks (want to create multiple of these at some point)
{
    public string Name {get; set;}

    public int InputDevice {get; set;}

    public float Volume {get; set;} = 1.0f;

    public AudioFileReader? Audio {get; set;}

    public string? FilePath {get; set;}

    public bool IsMuted {get; set;}

    public bool IsSolo {get; set;}

    public bool IsRecording {get; set;}

    
}