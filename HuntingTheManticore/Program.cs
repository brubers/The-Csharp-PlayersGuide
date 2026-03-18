int roundNumber, cityHealth, manticoreHealth, manticoreLocation, damageExpected, desiredRange;

roundNumber = 1;
cityHealth = 15;
manticoreHealth = 10;

Console.Write("Player 1, how far away from the city do you want to station the Manticore? ");
manticoreLocation = Convert.ToInt32(Console.ReadLine());

Console.Clear();

Console.WriteLine("Player 2, it is your turn");

while (cityHealth > 0 && manticoreHealth > 0)
{
    Console.WriteLine($"STATS: Round: {roundNumber} City: {cityHealth}/15 Manticore: {manticoreHealth}/10");
    if (roundNumber % 3 == 0 && roundNumber % 5 == 0)
    {
        damageExpected = 10;
        Console.WriteLine("The cannon is expected to deal 10 damage this round.");
    }
    else if (roundNumber % 3 == 0)
    {
        damageExpected = 3;
        Console.WriteLine("The cannon is expected to deal 3 damage this round.");
    }
    else if (roundNumber % 5 == 0)
    {
        damageExpected = 5;
        Console.WriteLine("The cannon is expected to deal 5 damage this round.");
    }
    else
    {
        damageExpected = 1;
        Console.WriteLine("The cannon is expected to deal 1 damage this round.");
    }

    Console.Write("Enter desired cannon range: ");
    desiredRange = Convert.ToInt32(Console.ReadLine());

    if (desiredRange < manticoreLocation)
    {
        Console.WriteLine("That round FELL SHORT of the target.");
    }
    else if (desiredRange > manticoreLocation)
    {
        Console.WriteLine("That round OVERSHOT the target.");
    }
    else
    {
        Console.WriteLine($"That round was a DIRECT HIT! The cannon deals {damageExpected} damage.");
        manticoreHealth -= damageExpected;
    }
    if (manticoreHealth > 0)
    {
        cityHealth -= 1;
    }
    roundNumber++;
    Console.WriteLine("---------------------------------");
}

if (cityHealth <= 0) 
{
    Console.WriteLine("The city of Consolas has been destroyed! The Manticore reigns supreme!");
}
else
{
    Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
}