namespace MyMauiApp;

using NAudio.Dsp;
using NAudio.Wave;

public class RecordingEngine
{
    private WaveInEvent? waveIn;
    private WaveFileWriter? waveFile;
    public bool isRecording {get; private set;}
    public event Action<string>? RecordingFinished;

    public void StartRecording(int deviceNumber, string filename)
    {
        if(isRecording)
        {
            return;
        }
        var waveFormat = new WaveFormat(44100, 1);

        waveFile = new WaveFileWriter(filename,waveFormat);

        waveIn = new WaveInEvent();
        waveIn.DeviceNumber = deviceNumber;
        waveIn.WaveFormat = waveFormat;

        waveIn.DataAvailable += (s, e) =>
        {
            waveFile.Write(e.Buffer, 0, e.BytesRecorded);
        };

        waveIn.RecordingStopped += (s, e) =>
        {
            waveFile?.Dispose();
            waveFile = null;

            waveIn?.Dispose();
            waveIn = null;

            isRecording = false;

            RecordingFinished?.Invoke(filename);
        };

        waveIn.StartRecording();
        isRecording = true;
    }

    public void StopRecording()
    {
        waveIn?.StopRecording();
    }
}