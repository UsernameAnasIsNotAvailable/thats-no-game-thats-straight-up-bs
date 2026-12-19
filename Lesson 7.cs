using System;

public class Lesson7
{
    //Lesson 7: Recursion + Using call stacks
    //Oh, looks like I already did recursion
    //Apparently its just when a function calls itself
    /*
    something func(something something){
        base_case(); //Base case (where recursion might end)

        return (or not) func(something something) //Recursive case
    }
    */
    //bro we even covered pass by value/reference tf

    static int n;

    static void tryn() { try { n = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryn(); } } //recursion before the recursion muehehehehe

    //okay nvm were not gonna use ts
    static int SumTo(int n)
    {
        if (n == 0)
        {
            return 0;
        }
        return n + SumTo(n - 1);
    }

    static double Fibonacci(int n)
    {
        var x = Math.Pow(1.0 + Math.Sqrt(5), n) / 2.0;
        var y = Math.Pow(1.0 - Math.Sqrt(5), n) / 2.0;
        return (x - y) / Math.Sqrt(5);
    }

    public static void L7Main()
    {
        Console.WriteLine("Enter Number: ");
        tryn();
        double test = Fibonacci(5);
        Console.WriteLine($"{test}");
    }
}