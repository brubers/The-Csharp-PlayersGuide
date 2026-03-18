Console.WriteLine("How many provinces do you have?");
string provincesText = Console.ReadLine();
int provinces = Convert.ToInt32(provincesText);

Console.WriteLine("How many duchies do you have?");
string duchiesText = Console.ReadLine();
int duchies = Convert.ToInt32(duchiesText);

Console.WriteLine("How many estates do you have?");
string estatesText = Console.ReadLine();
int estates = Convert.ToInt32(estatesText);

int totalPoints = (estates * 1) + (duchies * 3) + (provinces * 6);

Console.WriteLine("The total points is: " + totalPoints);

