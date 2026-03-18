for (int cannonType = 1; cannonType <= 100; cannonType++)
{
    if (cannonType % 3 == 0 && cannonType % 5 == 0)
    {
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.WriteLine($"{cannonType}: Fire and Eletric");
    }
    else if (cannonType % 3 == 0)
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.WriteLine($"{cannonType}: Fire");
    }
    else if (cannonType % 5 == 0)
    {
        Console.BackgroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"{cannonType}: Eletric");
    }
    else
    {
        Console.ResetColor();
        Console.WriteLine($"{cannonType}: Normal");
    }
}