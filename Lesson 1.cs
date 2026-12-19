using System;

public class Lesson1
{
    //Lesson 1: Input, Output and string formatting (interpolation)

    static int heightIN = 67;
    static double weightLB = 110;
    static string fullName = "Max Imumoccupancyonehundredandtwenty";
    public static void L1Main()
    {
        string myName = Console.ReadLine();
        Console.WriteLine($"Full name: {fullName}\nHeight (in): {heightIN}\nWeight (lb): {weightLB}"); //dont need \n at the end because cw() does it automatically unlike printf() or std::cout
    }
}