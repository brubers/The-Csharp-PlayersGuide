Console.WriteLine("Digit the time:");
string input = Console.ReadLine();

int numberDigited = Convert.ToInt32(input);

if (numberDigited % 2 == 0) //even
{
    Console.WriteLine("Tick");
}
else //odd
{
    Console.WriteLine("Tock");
}

