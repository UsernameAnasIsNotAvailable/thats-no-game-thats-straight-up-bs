using System;

public class trash
{
    //idfk anymore
    static (string, int)[] enemies = new (string, int)[5];
    static (string, int) player = ("Stupid player", 200);
    static int[] damagelvls = { 20, 40, 67, 80 };
    static Random dice = new Random();
    static void AddEnemies((string, int)[] names)
    {
        for (int i = 0; i < names.Length; i++)
        {
            Console.Write("Add an enemy: ");
            string e = Console.ReadLine();
            names.Append((e, 100));
        }
    }
    static (string, int) SpawnEnemy()
    {
        return enemies[dice.Next(enemies.Length - 1)];
    }
    //static int CalculateDamage(int attack, int defence) { return attack - defence; } //DONT USE "STAITC" KEYWORD IT RUINS STUFFds
    static int TakeDamage(int damage) { return player.Item2 -= damage; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
    static int GiveDamage((string, int) enemy, int choice) { return enemy.Item2 -= damagelvls[choice - 1]; } //intended for user to write as "TakeDamage(CalculateDamage(attack,defence))"
    static int Heal() { return player.Item2 = Math.Min(100, player.Item2 += 20); }
    static bool is_alive() { return player.Item2 >= 0; }
    static bool won((string, int) enemy) { return enemy.Item2 >= 0; }
    static void status() { Console.WriteLine($"{player.Item1}: {player.Item2}"); }
    public static void game_Main()
    {
        AddEnemies(enemies);
        Console.Clear();
        status();
        Console.WriteLine("Choose your attack:\n1. Attack\n2.Very Attack\n3. Domain Expansion\n4. [REDACTED]");
        int choice;
        void trychoice()
        {
            try
            {
                choice = int.Parse(Console.ReadLine());
                if (choice - 1 > 3 || choice - 1 < 0)
                {
                    Console.WriteLine("Invalid Range.");
                    trychoice();
                }
            }
            catch (FormatException) { Console.Write("Incorrect type, try again! "); trychoice(); }
        }
        trychoice();
        (string, int) enemy = SpawnEnemy();
        
        Console.Clear();
        Console.WriteLine($"You did {GiveDamage(SpawnEnemy(), choice)} damage!");
        game_Main();
        //GiveDamage(SpawnEnemy(), CalculateDamage()); //what the FUCK am i doing
    }
}