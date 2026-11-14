using System;
using NAudio.Wave;

namespace Recorder{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("Name Your Song:");
            string filename = Console.ReadLine();

            //Specifically for WAV files which I think only work on windows, but this should be how others work?
            //I'd like it if we could implement a start like this and one where you say how long instead of just till button press
            filename+=".wav";
            Console.WriteLine("Press any key to start");
            Console.ReadKey();
            var waveFormat = new WaveFormat(44100, 1);
            using (var waveFile = new WaveFileWriter(filename, waveFormat))
            {
                using (var waveIn = new WaveInEvent())
                {
                    waveIn.WaveFormat = waveFormat;

                    waveIn.DataAvailable+=(s,e) =>
                    {
                        waveFile.Write(e.Buffer,0,e.BytesRecorded);
                    };

                    waveIn.StartRecording();
                    Console.WriteLine("Recording started, press any key to end");
                    Console.ReadKey();
                    waveIn.StopRecording();
                    Console.WriteLine("Recording Stopped.");

                }
            }
            Console.WriteLine("Audio Recorded and saved as "+filename);
        }
    }
}