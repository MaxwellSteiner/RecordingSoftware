using System;
using System.Diagnostics;
using System.Net;
using NAudio.Midi;
using NAudio.Wave;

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
                            Console.WriteLine("Please enter a valid file type \n(wav, mp3)");
                            continue;
                        }
                    }
                    catch(Exception e)
                    {
                        //Out of bounds exception on splitImp[1] if they only press r
                        Console.WriteLine("Please specify the type of file you are recording to!");  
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
                            Console.WriteLine("Please specify if you want to loop off a button press (b) or after a set time (t)");
                            continue;
                        }
                    }
                    catch(Exception e)
                    {
                        //Out of bounds exception on splitImp[1] if they only press r
                        Console.WriteLine("Please specify the type of file you are recording to!");  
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
                    //Feel free to add more file types if you think you're up for it!
                    Console.WriteLine("Please specify if you want to loop off a button press (b) or after a set time (t)");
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
        //The idea is that we run this is a thread in the looper so we can pass through a predefined filepath
        //We would play all at once and since we're always reading for same line they all pause at once
        static void playBack(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                Console.WriteLine("No file name?");
                return;
            }
            try
            {
                using(var audioFile = new AudioFileReader(filePath))
                {
                    using(var outputDevice=new WaveOutEvent())
                    {
                        outputDevice.Init(audioFile);
                        outputDevice.Play();
                        Console.WriteLine("Press any key to end");
                        Console.ReadKey(); //maybe we can always be reading for a pause key?
                        outputDevice.Stop();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error "+e.Message);
            }
        }


    }
}