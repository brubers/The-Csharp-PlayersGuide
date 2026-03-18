Console.WriteLine("How many eggs was gathered today?");

string numberEggsText = Console.ReadLine();
int numberEggs = Convert.ToInt32(numberEggsText);

int eggsForSisters = numberEggs / 4;
int eggsForDuckBear = numberEggs % 4;

Console.WriteLine("Each sister will get " + eggsForSisters + " eggs(s).");
Console.WriteLine("The DuckBear gets " + eggsForDuckBear + " egg(s).");