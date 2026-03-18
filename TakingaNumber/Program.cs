
//int result = AskForNumber("Enter a number:");

int AskForNumber(string text)
{
    Console.WriteLine(text);
    return int.Parse(Console.ReadLine());
}

//int result = AskForNumberInRange("Enter a number between 1 and 10:", 1, 10);
int AskForNumberInRange(string text, int min, int max)
{
    while (true)
    {
        Console.WriteLine(text);
        int number = int.Parse(Console.ReadLine());
        if (number >= min && number <= max)
        {
            return number;
        }
        Console.WriteLine("Try again.");
    }
}