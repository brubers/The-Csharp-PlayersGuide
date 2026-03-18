Console.WriteLine("The following items area available");
Console.WriteLine("1 - Rope");
Console.WriteLine("2 - Torches");
Console.WriteLine("3 - Climbing Equipment");
Console.WriteLine("4 - Clean Water");
Console.WriteLine("5 - Machete");
Console.WriteLine("6 - Canoe");
Console.WriteLine("7 - Food Supplies");

Console.Write("What is your name? ");
string userName = Console.ReadLine();
Console.Write("What number do you want to see the price of? ");
string userValue = Console.ReadLine();
int userValueAsInt = Convert.ToInt32(userValue);

switch (userValueAsInt)
{
    case 1:
        if (userName == "Bruna")
            Console.WriteLine("Rope costs 5 gold.");
        else
            Console.WriteLine("Rope costs 10 gold.");
        break;
    case 2:
        if (userName == "Bruna")
            Console.WriteLine("Torches cost 7 gold.");
        else
            Console.WriteLine("Torches cost 15 gold.");
        break;
    case 3:
        if (userName == "Bruna")
            Console.WriteLine("Climbing Equipment costs 12 gold.");
        else
            Console.WriteLine("Climbing Equipment costs 25 gold.");
        break;
    case 4:
        if (userName == "Bruna")
            Console.WriteLine("Clean Water costs 0.5 gold.");
        else
            Console.WriteLine("Clean Water costs 1 gold.");
        break;
    case 5:
        if (userName == "Bruna")
            Console.WriteLine("Machete costs 10 gold.");
        else
            Console.WriteLine("Machete costs 20 gold.");
        break;
    case 6:
        if (userName == "Bruna")
            Console.WriteLine("Canoe costs 100 gold.");
        else
            Console.WriteLine("Canoe costs 200 gold.");
        break;
    case 7:
        if (userName == "Bruna")
            Console.WriteLine("Food Supplies cost 0.5 gold.");
        else
            Console.WriteLine("Food Supplies cost 1 gold.");
        break;
    default:
        Console.WriteLine("Sorry! We don't have that item available.");
        break;
}
