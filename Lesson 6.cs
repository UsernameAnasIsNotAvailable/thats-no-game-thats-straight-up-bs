using System;

public class Lesson6
{
    //Lesson 6: Arrays

    static int[] x = new int[5];
    static string[] z = new string[5];
    static int input;
    static string input_s;

    static void tryinput() { try { input = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryinput(); } }

    public static void L6Main()
    {
        for (int y = 0; y < 5; ++y)
        {
            Console.Write($"Enter the {y + 1}th score: ");
            tryinput();
            x[y] = input;
            Console.Write($"Enter the scorer's name: ");
            input_s = Console.ReadLine();
            z[y] = input_s;
        }
        Console.WriteLine("The scores are: ");
        for (int a = 0; a < 5; ++a) { Console.WriteLine($"{z[a]}: {x[a]}"); }
        Console.WriteLine($"The average score is {(x[0] + x[1] + x[2] + x[3] + x[4]) / 5}");
        Console.WriteLine($"The highest score is {x.Max()}");
        Console.WriteLine($"The lowest score is {x.Min()}");
    }
}