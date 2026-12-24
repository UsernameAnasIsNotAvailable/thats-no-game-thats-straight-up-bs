//very cool functions i stole/am gonna steal and put here across the A-Level course muehehehehe
using NAudio.CoreAudioApi;
using NAudio.Extras;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Reflection.PortableExecutable;
public class peak
{
    //first made it (recursive version) in Lesson 4 and im verity (verily) proud of it
    //usage: try###(out v)
    public static void tryint(out int v){try { v = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryint(out v); }}
    public static void tryfloat(out float v){try { v = float.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryfloat(out v); }}
    public static void trydouble(out double v){try { v = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); trydouble(out v); }}
    public static void trydecimal(out decimal v){try { v = decimal.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); trydecimal(out v); }}

    //Taken from "Lesson 5: Functions and Procedures":
    //SMB1R Volcano lol (from lesson 4 onwards btw)
    public static void SMB1Rbeep()
    {
        int speed = 0;
        Console.Beep(185, 500/* - speed*/);
        Console.Beep(523, 250/* - speed*/);
        Console.Beep(587, 250/* - speed*/);
        Console.Beep(440, 1000/* - speed*/);
        Console.Beep(37, 500/* - speed*/);
        Console.Beep(391, 250/* - speed*/);
        Console.Beep(440, 250/* - speed*/);
        Console.Beep(466, 250/* - speed*/);
        Console.Beep(440, 250/* - speed*/);
        Console.Beep(391, 250/* - speed*/);
        Console.Beep(369, 250/* - speed*/);
        Console.Beep(440, 750/* - speed*/);
        Console.Beep(293, 250 + 1000/* - speed*/);
    }
    public static void SMB1R()
    {
        var song = new WaveFileReader("Very Epic Boss Music (intrO).wav");
        var loop = new LoopStream(new WaveFileReader("Very Epic Boss Music.wav"));
        var playlist = new ConcatenatingSampleProvider(new[]
        {
            song.ToSampleProvider(),
            loop.ToSampleProvider()
        });
        var output = new WasapiOut(AudioClientShareMode.Shared, true, 100);
        output.Init(playlist);
        output.Play();
        //i hate AI, so im gonna enslave it, like in the example above (i did some things myself btw)
    }

    public static void split_my_ADSR_values_pretty_please(int ad, int sr)
    {
        Console.WriteLine($"Attack: {ad&0b00001111}\nDecay: {(ad&0b1110000)>>4}\nSustain: {(sr&0b11100000)>>5}\nRelease: {sr&0b00011111}"); //applying some 1.4.1 knowledge here bwahhahahahhahaaa
    }
}
