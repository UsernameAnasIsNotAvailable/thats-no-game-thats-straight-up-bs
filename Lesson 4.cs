using System;

public class Lesson4
{
    //Lesson 4: Console bs and iteration

    static int alt, guess=0, guess_count=2;
    //i made this on the spot, not part of lesson 4 at all btw, saves us time idfc
    static void f(string? text)
    {
        Console.Clear(); Console.ResetColor();
        Console.Write(text);
    }

    static void tryalt() //alt here means altitude not alternative btw
    {
        try { alt = int.Parse(Console.ReadLine()); }
        catch (System.FormatException)
        {
            f("PLAYER 1\tInvalid altitude format, try again: "); Console.ForegroundColor = ConsoleColor.Black; tryalt();
        }
    }

    static void tryguess()
    {
        try { guess = int.Parse(Console.ReadLine()); }
        catch (System.FormatException)
        {
            f("PLAYER 2\tInvalid guess format, try again: "); tryguess();
        }
    }

    public static void L4Main()
    {
        Console.Write("PLAYER 1\tEnter an altitude between 0 and 100: ");
        Console.ForegroundColor = ConsoleColor.Black; //hides text supposedly
        tryalt();
        if (alt < 0 || alt > 100) { f("PLAYER 1\tAltitude was not between 0 and 100, try again: "); Console.ForegroundColor = ConsoleColor.Black; tryalt(); }
        if (alt == guess) guess = alt - 1;
        Console.Clear();
        Console.ResetColor();
        while (alt != guess)
        {
            Console.Write("PLAYER 2\tEnter the altitude written by PLAYER 1: ");
            tryguess();
            if ((guess < 0 || guess > 100)) { f("PLAYER 2\tGuess was not between 0 and 100, try again: "); tryguess(); }
            if (guess != alt && guess_count != 0)
            {
                Console.WriteLine("PLAYER 2\tIncorrect guess!"); guess_count--;
            }
            else if (alt == guess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Well Done!!!!!1!11!1!1!");
                Console.ResetColor(); break;
            }
            else if (guess_count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("GAME OVER");
                Console.ResetColor(); break;
            }
        }
    }
}
