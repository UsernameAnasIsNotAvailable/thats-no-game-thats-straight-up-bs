using System;

public class Lesson2
{
    //Lesson 2: Data types and casting (i did try-catch too bc im bored and going a bit ahead)

    static int shoeSize, age;
    static decimal v1=0, v2;
    public static void L2Main()
    {
        Console.Write("What is your shoe size? ");
        try { shoeSize = int.Parse(Console.ReadLine()); }
        catch (FormatException) { shoeSize = 0; Console.WriteLine("You gave a wrong output, so ur not getting an output LMAO"); }
        //Console.ReadLine() returns string, you need int so use type.Parse()
        Console.Write("What is your age? ");
        try { age = int.Parse(Console.ReadLine()); Console.WriteLine($"Your age in 5 years will be {age + 5}"); }
        catch (FormatException) { age = 0; Console.WriteLine("You gave a wrong output, so ur not getting an output LMAO"); }
        //operand: whatever values an arithmetic/instruction is using
        Console.Write("enter value for first number: ");
        try { v1 = decimal.Parse(Console.ReadLine()); } catch (FormatException) { }
        Console.Write("enter value for second number: ");
        try { v2 = decimal.Parse(Console.ReadLine()); } catch (FormatException) { v2 = 1; }
        Console.WriteLine($"Your quotient is {v1 / v2}");

    }
}