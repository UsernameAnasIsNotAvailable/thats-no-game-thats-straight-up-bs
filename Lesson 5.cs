using System;

public class Lesson5
{
    //Lesson 5: Functions and Procedures

    static int add()
    {
        int x, y;
        void tryx() //nested loop to try and get x and y to be the right types
        {
            try { x = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); }
        }
        void tryy()
        {
            try { y = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryy(); }
        }
        Console.Write("Enter an integer: ");
        tryx(); //since tryx() is called in itself, it repeats forever until a correct value is inputted
        Console.Write("Enter another integer: ");
        tryy(); //since tryy() is called in itself, it repeats forever until a correct value is inputted
        Console.WriteLine($"Your total is {x + y}."); return x + y;
    }

    static bool is_even()
    {
        int x;
        Console.Write("Enter your number: ");
        void tryx() //usually tryx(), tryy() etc will do the same thing in this file
        {
            try { x = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); }
        }
        tryx();
        bool e = x % 2 == 0;
        Console.WriteLine(e ? "Your number is even. " : "Your number is odd."); return e;
    }

    static double avg()
    {
        double x, y, z;
        Console.Write("Enter your first number: ");
        void tryx() { try { x = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); } }
        tryx();
        Console.Write("Enter your second number: ");
        void tryy() { try { y = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryy(); } }
        tryy();
        Console.Write("Enter your third number: ");
        void tryz() { try { z = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryz(); } }
        tryz();
        Console.WriteLine($"Your average is {(x + y + z) / 3}"); return (x + y + z) / 3;
    }

    static string input = "";

    public static void L5Main()
    {
        Console.WriteLine("Enter one of the following numbers to play theire respective minigame:\n1. Adder\n2. Even/Odd Checker\n3. Grade Averager");
        input = Console.ReadLine();
        if (input == "1") { add(); L5Main(); }
        else if (input == "2") { is_even(); L5Main(); }
        else if (input == "3") { avg(); L5Main(); }
        else if (input.ToLower() == "exit") Environment.Exit(0); //break exits the loop so the program finishes (yay i dont have to make an abort() function)
        else if (input == "") L5Main();
        else
        {
            Console.Write("Invalid input, ");
            L5Main();
        }

        int speed = 0;
        /*SMB1R Volcano lol
        Console.Beep(185, 500-speed);
        Console.Beep(523, 250-speed);
        Console.Beep(587, 250-speed);
        Console.Beep(440, 1000-speed);
        Console.Beep(37, 500-speed);
        Console.Beep(391, 250-speed);
        Console.Beep(440, 250-speed);
        Console.Beep(466, 250-speed);
        Console.Beep(440, 250-speed);
        Console.Beep(391, 250-speed);
        Console.Beep(369, 250-speed);
        Console.Beep(440, 750-speed);
        Console.Beep(293, 250+1000-speed);*/
        L5Main();
    }
}



//Lesson 5.5 can go kis (keep itself safe) btw

//Lesson 5.5: something something idfk
/*int health = 100;
int evil_health = 100;
int CalculateDamage(int attack, int defence) { return attack - defence; } //DONT USE "STAITC" KEYWORD IT RUINS STUFFds
int TakeDamage(int damage) { return health -= damage; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
int GiveDamage(int damage) { return evil_health -= damage; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
int Heal() { return health += Math.Max(0, health += 20); }
bool is_alive() { return health >= 0; }
bool won() { return evil_health >= 0; }
void status() { Console.WriteLine($"Character: {health}\nEvil Character: {evil_health}"); }
void mainloop()
{
    SMB1R();
    status();
    Console.WriteLine("Choose your attack:\n1. Attack\n2.Very Attack\n3. Domain Expansion");
    int choice;
    void trychoice() { try { choice = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); trychoice(); } }
    trychoice();
    if (choice == 1)
    {
        //GiveDamage()
    }
}*/