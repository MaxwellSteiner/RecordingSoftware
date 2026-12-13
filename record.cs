using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using NAudio.Midi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Recorder{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("Welcome to Terminal Looper \nby Max \"Superfry\" Steiner & Owne \"The Frazz\" Van Brunt! \nType h for help");
            while (true)
            {
                //General Console Input
                string tImp = Console.ReadLine();
                //Splits by word, so we can have input like >"r wav", use r method with wav as instruction
                string[] splitImp = tImp.ToLower().Split(' ');
                //help
                if (splitImp[0] == "h")
                {
                    //are they asking for a specific function?
                    if (splitImp.Length > 1)
                    {
                        helpDesk(splitImp[1]);
                        continue;
                    }
                    //general help
                    helpDesk();
                    continue;
                }
                //recording
                if (splitImp[0] == "r")
                {
                    try
                    {
                        switch(splitImp[1]) 
                        {
                        case "wav":
                            recordSimple(0);
                            continue;
                        case "mp3":
                            recordSimple(1);
                            continue;
                        default:
                            //Feel free to add more file types if you think you're up for it!
                            recordSimple(0);
                            continue;
                        }
                    }
                    catch(Exception e)
                    {
                        //Out of bounds exception on splitImp[1] if they only press r
                        //I've decided I don't even care, you're getting a wav file if you made it this far
                        recordSimple(0);  
                    }
                    
                }
                //looping
                if (splitImp[0] == "l")
                {
                    try
                    {
                        //NOT YET PUT TOGETHER
                    switch(splitImp[1]) 
                        {
                        case "b":
                            //loops when they press a button, more like a guitar pedal
                            continue;
                        case "t":
                            //loops after x seconds, more like a korg
                            continue;
                        default:
                            //Maybe we should just choose to default to b
                            loopStation();
                            continue;
                        }
                    }
                    catch(Exception e)
                    {
                        //Out of bounds exception on splitImp[1] if they only press r
                        Console.WriteLine("Please specify the type of loop you want to do!");  
                    }
                }
            }
        }
        //General page for them to get started
        static void helpDesk()
        {
            Console.WriteLine("~~~Terminal Looper~~~\n");
            Console.WriteLine("Terminal Looper is first and foremost a music creation tool, and to that end we have several baked in tools for you to try out");
            Console.WriteLine("If you'd like to learn more about a given tool call help again but pass through the key to the function you want to know about!\n");
            Console.WriteLine("Common functions:");
            Console.WriteLine("Help\n>h [function]");
            Console.WriteLine("Record\n>r [file type]");
            Console.WriteLine("Start Live Looping Session\n>l");
        }
        //Overload for if they have specific question about function
        static void helpDesk(string task)
        {
            switch (task)
            {
                case "h":
                    Console.WriteLine("h [function]");
                    Console.WriteLine("The help function is a good way to get started with Terminal Looper. When called with no inputs it will give you a list of all possible commands.");
                    Console.WriteLine("When called with an input it will tell you what that function does and how it is used.");
                    break;
                case "r":
                    Console.WriteLine("r [file type]");
                    //MAKE SURE TO UPDATE THIS IF YOU ADD MORE
                    Console.WriteLine("Currently Accepted File Types: MP3, WAV");
                    Console.WriteLine("This is the simple audio recording function. Pass through a file type and if will save the recording as that type of file.");
                    Console.WriteLine("Currently the recording function will use the default microphone as defined in user settings on your computer.");
                    break;
                case "l":
                    Console.WriteLine("l [type]");
                    //Fill out with more info when we make it
                    Console.WriteLine("This is the live looping command and will start a live looping session.");
                    Console.WriteLine("For the type of session you want to start, you can either loop by a set time: t");
                    Console.WriteLine("Or you can loop via a button press: b");
                    break;
                default:
                    Console.WriteLine("Unrecognized function");
                    break;

            }
        }
        static void recordSimple(int recType)
        {
            Console.WriteLine("Name Your Recording:");
            string filename = Console.ReadLine();

            //Specifically for WAV files which I think only work on windows, but this should be how others work?
            //I'd like it if we could implement a start like this and one where you say how long instead of just till button press
            switch(recType) 
            {
                case 0:
                    filename+=".wav";
                    break;
                case 1:
                    filename+=".mp3";
                    break;
                default:
                    filename+=".wav";
                break;
            }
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
        //Handles audio looping over and over again
        
        //Looping playback for looping purposes
        //you can hear... and then hear again!
        static bool doneWithThis;
        static void playBack(object? filePath)
        {
            string fixedPath = (string)filePath;
            try
            {
                var audioFile = new AudioFileReader(fixedPath);
                var loopStream = new LoopStream(audioFile);
                var outputDevice = new WaveOutEvent();

                outputDevice.Init(loopStream);
                outputDevice.Play();
                doneWithThis=true;
                while (!doneWithThis)
                {
                    //we need to find a better way to do nothing
                    //URGENT
                    //Like, this is bad, dude
                }
                outputDevice.Stop();
            }
            catch (Exception e)
            {
                Console.WriteLine("error "+e.Message);
            }
        }
        static async Task loopStation()
        {
            long timeWeLive; //I was having scope issues, this is how long subsequent loops are
            Console.WriteLine("Name Your Recording:");
            string filename = Console.ReadLine();
            filename+=".wav";
            string filenameOne="tempfellaOne.wav";
            var waveFormat = new WaveFormat(44100, 1);
            using (var waveFile = new WaveFileWriter(filenameOne, waveFormat))
            {
                using (var waveIn = new WaveInEvent())
                {
                    waveIn.WaveFormat = waveFormat;

                    waveIn.DataAvailable+=(s,e) =>
                    {
                        waveFile.Write(e.Buffer,0,e.BytesRecorded);
                    };
                    Console.WriteLine("Press any key to start");
                    Console.ReadKey();
                    waveIn.StartRecording();
                    Stopwatch stopwatch = Stopwatch.StartNew(); //Set so that a loop will never be longer
                    Console.WriteLine("Recording started, press any key to set loop");
                    Console.ReadKey();
                    stopwatch.Stop();
                    waveIn.StopRecording();
                    timeWeLive = stopwatch.ElapsedMilliseconds; //again, scope issues
                    Console.WriteLine("Loop Initialized");
                }
            }
            bool loopTheWorld=true;
            string filenameTwo="tempfella.wav";
            while (loopTheWorld)
            {
                using(var reader1 = new AudioFileReader(filenameOne))
                {
                    var mixer = new MixingSampleProvider(new[] { reader1 });
                    WaveFileWriter.CreateWaveFile16(filename, mixer);
                }
                Thread playa = new Thread(playBack);
                playa.Start(filename); //This doesn't work
                Console.WriteLine("Press any key to start another loop, q to quit.");
                string loopInnerGuy = Console.ReadLine();
                if (loopInnerGuy == "q")
                {
                    loopTheWorld=false; //give me somethin' to break...
                }
                else
                {
                    using (var waveFile = new WaveFileWriter(filenameTwo, waveFormat))
                    {
                        using (var waveIn = new WaveInEvent())
                        {
                            waveIn.WaveFormat = waveFormat;

                            waveIn.DataAvailable+=(s,e) =>
                            {
                                waveFile.Write(e.Buffer,0,e.BytesRecorded);
                            };
                            Console.WriteLine("Press any key to start");
                            Console.ReadKey();
                            waveIn.StartRecording();
                            await Task.Delay((int)timeWeLive); //instead of key press it's how long the song is
                            waveIn.StopRecording();
                        }
                    }
                    doneWithThis = true;
                    //mixing them together
                    //might be loud
                    using(var reader1 = new AudioFileReader(filenameOne))
                    using(var reader2 = new AudioFileReader(filenameTwo))
                    {
                        var mixer = new MixingSampleProvider(new[] { reader1, reader2 });
                        WaveFileWriter.CreateWaveFile16(filename, mixer);
                    }
                }
            }
        }
    }
    public class LoopStream : WaveStream
        {
            private readonly WaveStream sourceStream;

            public LoopStream(WaveStream sourceStream)
            {
                this.sourceStream = sourceStream;
            }

            public override WaveFormat WaveFormat => sourceStream.WaveFormat;

            public override long Length => long.MaxValue;

           public override long Position
            {
            get => sourceStream.Position;
            set => sourceStream.Position = value;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                int totalBytesRead = 0;

               while (totalBytesRead < count)
                {
                    int bytesRead = sourceStream.Read(
                        buffer,
                        offset + totalBytesRead,
                        count - totalBytesRead
                    );

                    if (bytesRead == 0)
                    {
                        sourceStream.Position = 0;
                    }
                    else
                    {
                        totalBytesRead += bytesRead;
                    }
                }

                return totalBytesRead;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    sourceStream.Dispose();

                base.Dispose(disposing);
            }
        }
}