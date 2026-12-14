//"Program.cs" is similar to C++'s "main.cpp", it has "public static void Main()" which exactly is "int main()"

//SMB1R Volcano lol (from lesson 4 onwards btw)
void SMB1R()
{
    int speed = 0;
    Console.Beep(185, 500 - speed);
    Console.Beep(523, 250 - speed);
    Console.Beep(587, 250 - speed);
    Console.Beep(440, 1000 - speed);
    Console.Beep(37, 500 - speed);
    Console.Beep(391, 250 - speed);
    Console.Beep(440, 250 - speed);
    Console.Beep(466, 250 - speed);
    Console.Beep(440, 250 - speed);
    Console.Beep(391, 250 - speed);
    Console.Beep(369, 250 - speed);
    Console.Beep(440, 750 - speed);
    Console.Beep(293, 250 + 1000 - speed);
}

//Lesson 0: Setting up C#
/*using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

Console.WriteLine("Hello C#");*/

//Lesson 1: Input, Output and string formatting (interpolation)
/*int heightIN = 67;
double weightLB = 110;
string fullName = "Max Imumoccupancyonehundredandtwenty";
Console.WriteLine($"Full name: {fullName}\nHeight (in): {heightIN}\nWeight (lb): {weightLB}"); //dont need \n at the end because cw() does it automatically unlike printf() or std::cout
string myName = Console.ReadLine();*/

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//Lesson 2: Data types and casting (i did try-catch too bc im bored and going a bit ahead)
/*Console.Write("What is your shoe size? ");
int shoeSize;
try { shoeSize = int.Parse(Console.ReadLine()); }
catch (FormatException) { shoeSize = 0; Console.WriteLine("You gave a wrong output, so ur not getting an output LMAO"); }
//Console.ReadLine() returns string, you need int so use type.Parse()
Console.Write("What is your age? ");
int age;
try { age = int.Parse(Console.ReadLine()); Console.WriteLine($"Your age in 5 years will be {age + 5}"); }
catch (FormatException) { age = 0; Console.WriteLine("You gave a wrong output, so ur not getting an output LMAO"); }
//operand: whatever values an arithmetic/instruction is using
Console.Write("enter value for first number: ");
decimal v1 = 0; try { v1 = decimal.Parse(Console.ReadLine()); } catch (FormatException) { } 
Console.Write("enter value for second number: ");
decimal v2; try { v2 = decimal.Parse(Console.ReadLine()); } catch (FormatException) { v2 = 1; }
Console.WriteLine($"Your quotient is {v1 / v2}");*/

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//Lesson 3: Operators and Logical statements
/*string pos = ""; //Will be concatenated to give final results
Console.Write("Enter your x coordniate: ");
long x = int.Parse(Console.ReadLine());
Console.Write("Enter your y coordniate: ");
long y = int.Parse(Console.ReadLine());

if (y > 0) pos += "N";
else if (y < 0) pos += "S";
if (x > 0) pos += "E";
else if (x < 0) pos += "W";

switch (pos)
{
    case "NW": Console.WriteLine("The enemy is in the north west."); break;
    case "NE": Console.WriteLine("The enemy is in the north east."); break;
    case "N": Console.WriteLine("The enemy is in the north."); break;
    case "SW": Console.WriteLine("The enemy is in the south west."); break;
    case "SE": Console.WriteLine("The enemy is in the south east."); break;
    case "S": Console.WriteLine("The enemy is in the south."); break;
    case "E": Console.WriteLine("The enemy is in the east."); break;
    case "W": Console.WriteLine("The enemy is in the west."); break;
    case "": Console.WriteLine("The enemy is here!"); break;
}*/

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//Lesson 4: Console bs and iteration
/*Console.Write("PLAYER 1\tEnter an altitude between 0 and 100: ");
Console.ForegroundColor = ConsoleColor.Black;
int alt;
void tryalt()
{
    try { alt = int.Parse(Console.ReadLine()); }
    catch (System.FormatException)
    {
        Console.Clear(); Console.ResetColor();
        Console.Write("PLAYER 1\tAltitude was not between 0 and 100, try again: "); Console.ForegroundColor = ConsoleColor.Black; tryalt();
    }
}
tryalt();
int guess = 0;
void tryguess()
{
    try { guess = int.Parse(Console.ReadLine()); }
    catch (System.FormatException)
    {
        Console.Clear(); Console.ResetColor();
        Console.Write("PLAYER 2\tAltitude was not between 0 and 100, try again: "); tryguess();
    }
}
int guess_count = 2;
if (alt == guess) guess = alt - 1;
Console.Clear();
Console.ResetColor();
while (alt != guess)
{
    Console.Write("PLAYER 2\tEnter the altitude written by PLAYER 1: ");
    tryguess();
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
}*/

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

//Lesson 5: Functions and Procedures
//using System.Net.Quic;
//static int add()
//{
//    int x, y;
//    void tryx() //nested loop to try and get x and y to be the right types
//    {
//        try { x = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); }
//    }
//    void tryy()
//    {
//        try { y = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryy(); }
//    }
//    Console.Write("Enter an integer: ");
//    tryx(); //since tryx() is called in itself, it repeats forever until a correct value is inputted
//    Console.Write("Enter another integer: ");
//    tryy(); //since tryy() is called in itself, it repeats forever until a correct value is inputted
//    Console.WriteLine($"Your total is {x+y}."); return x + y;
//}

//static bool is_even()
//{
//    int x;
//    Console.Write("Enter your number: ");
//    void tryx() //usually tryx(), tryy() etc will do the same thing in this file
//    {
//        try { x = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); }
//    }
//    tryx();
//    bool e = x % 2 == 0;
//    Console.WriteLine(e ? "Your number is even. " : "Your number is odd."); return e;
//}

//static double avg()
//{
//    double x, y, z;
//    Console.Write("Enter your first number: ");
//    void tryx() {try { x = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryx(); }}
//    tryx();
//    Console.Write("Enter your second number: ");
//    void tryy() {try { y = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryy(); }}
//    tryy();
//    Console.Write("Enter your third number: ");
//    void tryz() {try { z = double.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryz(); }}
//    tryz();
//    Console.WriteLine($"Your average is {(x+y+z)/3}"); return (x + y + z) / 3;
//}

//string input = "";
//void mainloop()
//{
//    Console.WriteLine("Enter one of the following numbers to play theire respective minigame:\n1. Adder\n2. Even/Odd Checker\n3. Grade Averager");
//    input = Console.ReadLine();
//    if (input == "1") { add(); mainloop(); }
//    else if (input == "2") { is_even(); mainloop(); }
//    else if (input == "3") { avg(); mainloop(); }
//    else if (input.ToLower() == "exit") Environment.Exit(0); //break exits the loop so the program finishes (yay i dont have to make an abort() function)
//    else if (input == "") mainloop();
//    else
//    {
//        Console.Write("Invalid input, ");
//        mainloop();
//    }
//}
//int speed = 0;
///*SMB1R Volcano lol
//Console.Beep(185, 500-speed);
//Console.Beep(523, 250-speed);
//Console.Beep(587, 250-speed);
//Console.Beep(440, 1000-speed);
//Console.Beep(37, 500-speed);
//Console.Beep(391, 250-speed);
//Console.Beep(440, 250-speed);
//Console.Beep(466, 250-speed);
//Console.Beep(440, 250-speed);
//Console.Beep(391, 250-speed);
//Console.Beep(369, 250-speed);
//Console.Beep(440, 750-speed);
//Console.Beep(293, 250+1000-speed);*/
//mainloop();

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

//Lesson 6: Arrays
/*int[] x = new int[5];
string[] z = new string[5];
    int input;
string input_s;
    void tryinput() { try { input = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryinput(); } }
for(int y=0;y<5;++y)
{
    Console.Write($"Enter the {y + 1}th score: ");
    tryinput();
    x[y] = input;
    Console.Write($"Enter the scorer's name: ");
    input_s = Console.ReadLine();
    z[y] = input_s;
}
Console.WriteLine("The scores are: ");
for(int a=0;a<5;++a) { Console.WriteLine($"{z[a]}: {x[a]}"); }
Console.WriteLine($"The average score is {(x[0] + x[1] + x[2] + x[3] + x[4]) / 5}");
Console.WriteLine($"The highest score is {x.Max()}");
Console.WriteLine($"The lowest score is {x.Min()}");*/

//Lesson 7: Recursion + Using a call stacks
//Oh, looks like I already did recursion
//Apparently its just when a function calls itself
/*
something func(something something){
    base_case(); //Base case (where recursion might end)

    return (or not) func(something something) //Recursive case
}
 */
//bro we even covered pass by value/reference tf
/*int n;
Console.WriteLine("Enter Number: ");
void tryn() { try { n = int.Parse(Console.ReadLine()); } catch (FormatException) { Console.Write("Incorrect type, try again! "); tryn(); } } //recursion before the recursion muehehehehe*/
//okay nvm were not gonna use ts
/*int SumTo(int n)
{
    if (n == 0)
    {
        return 0;
    }
    return n + SumTo(n - 1);
}

double Fibonacci(int n)
{
    var x = Math.Pow(1.0 + Math.Sqrt(5), n)/2.0;
    var y = Math.Pow(1.0 - Math.Sqrt(5), n)/2.0;
    return (x - y) / Math.Sqrt(5);
}

double test = Fibonacci(5);
Console.WriteLine($"{test}");*/

//idfk anymore
(string, int)[] enemies = new (string, int)[5];
(string, int) player = ("Stupid player", 200);
int[] damagelvls = { 20, 40, 67, 80 };
Random dice = new Random();
void AddEnemies((string, int)[] names)
{
    for (int i = 0; i < names.Length; i++)
    {
        Console.Write("Add an enemy: ");
        string e = Console.ReadLine();
        names.Append((e, 100));
    }
}
(string, int) SpawnEnemy()
{
    return enemies[dice.Next(enemies.Length - 1)];
}
AddEnemies(enemies);
//int CalculateDamage(int attack, int defence) { return attack - defence; } //DONT USE "STAITC" KEYWORD IT RUINS STUFFds
int TakeDamage(int damage) { return player.Item2 -= damage; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
int GiveDamage((string, int) enemy, int choice) { return enemy.Item2 -= damagelvls[choice-1]; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
int Heal() { return player.Item2 = Math.Min(100, player.Item2 += 20); }
bool is_alive() { return player.Item2 >= 0; }
bool won((string, int)enemy) { return enemy.Item2 >= 0; }
void status() { Console.WriteLine($"{player.Item1}: {player.Item2}"); }
void mainloop()
{
    Console.Clear();
    SMB1R();
    status();
    Console.WriteLine("Choose your attack:\n1. Attack\n2.Very Attack\n3. Domain Expansion\n4. [REDACTED]");
    int choice;
    void trychoice() { try {
            choice = int.Parse(Console.ReadLine());
            if (choice-1 > 3 || choice-1 < 0)
            {
                Console.WriteLine("Invalid Range.");
                trychoice();
            }
        } catch (FormatException) { Console.Write("Incorrect type, try again! "); trychoice(); } }
    trychoice();
    GiveDamage(SpawnEnemy(), CalculateDamage());
}