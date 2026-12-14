using System.Drawing;
using Microsoft.Maui.Graphics;
using NAudio.Wave;
namespace MyMauiApp;

public class WaveformView : GraphicsView
{
    private WaveformDrawable drawable;

    public WaveformView()
    {
        drawable = new WaveformDrawable();
        Drawable = drawable;
    }

    public void LoadWave(string filePath)
    {
        drawable.Samples.Clear(); 

        using var reader = new AudioFileReader(filePath);

        var sampleProvider = reader;

        List<float> rawSamples = new();

        float[] buffer = new float[44100];

        int read;

        while((read = sampleProvider.Read(buffer.AsSpan())) > 0)
        {
            for(int i = 0; i < read; i++)
            {
                rawSamples.Add(buffer[i]);
            }
        }


        int waveformWidth = 1000;

        int samplesPerPoint = 
            Math.Max(1, rawSamples.Count / waveformWidth);


        for(int i = 0; i < rawSamples.Count; i += samplesPerPoint)
        {
            float max = 0;

            for(int j = i; j < i + samplesPerPoint && j < rawSamples.Count; j++)
            {
                float value = Math.Abs(rawSamples[j]);

                if(value > max)
                    max = value;
            }

            drawable.Samples.Add(max);
        }

        Invalidate();
    }
    public void UpdatePlayhead(double position, double length)
    {
        drawable.PlaybackPosition = position;
        drawable.TrackLength = length;

        Invalidate();
    }


    public class WaveformDrawable : IDrawable
    {
        public List<float> Samples { get; } = new();
        public double PlaybackPosition { get; set; }
        public double TrackLength { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            
            if(Samples.Count == 0)
                return;

            float center = dirtyRect.Height / 2;

            float samplesPerPixel =
                (float)Samples.Count / dirtyRect.Width;


            canvas.StrokeColor = Colors.Gray;
            canvas.StrokeSize = 1;

            for(int x = 0; x < dirtyRect.Width; x++)
            {
                int index = (int)(x * samplesPerPixel);

                if(index >= Samples.Count)
                    break;


                float amplitude = Samples[index] * center;

                canvas.DrawLine(
                    0,
                    center,
                    dirtyRect.Width,
                    center
                );
                canvas.DrawLine(
                    x,
                    center - amplitude,
                    x,
                    center + amplitude
                );
            }
            
            if(TrackLength > 0)
            {
                float playheadX =
                    (float)(PlaybackPosition / TrackLength)
                    * dirtyRect.Width;

                canvas.StrokeSize = 3;
                canvas.StrokeColor = Colors.Red;

                canvas.DrawLine(
                    playheadX,
                    0,
                    playheadX,
                    dirtyRect.Height
                );
            }
        }
    }
}