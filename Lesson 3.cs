using System;

public class Lesson3
{
    //Lesson 3: Operators and Logical statements

    static string pos = ""; //Will be concatenated to give final results
    static long x, y;
    public static void L3Main()
    {
        Console.Write("Enter your x coordniate: ");
        x = int.Parse(Console.ReadLine());
        Console.Write("Enter your y coordniate: ");
        y = int.Parse(Console.ReadLine());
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
        }
    }
}
