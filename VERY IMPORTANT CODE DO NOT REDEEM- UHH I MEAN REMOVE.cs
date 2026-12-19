//very cool functions i stole/am gonna steal and put here across the A-Level course muehehehehe
using System;
public class peak
{
    //first made it (recursive version) in Lesson 4 and im verity (verily) proud of it
    public static void tryv(object? v){try { v = Convert.ChangeType(Console.ReadLine(), v.GetType()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryv(v); }}

    //Taken from "Lesson 5: Functions and Procedures":
    //SMB1R Volcano lol (from lesson 4 onwards btw)
    public static void SMB1R()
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

}
