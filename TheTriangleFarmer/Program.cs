Console.WriteLine("What is the base size of your triangle? ");
string baseSizeText = Console.ReadLine();
int baseSize = Convert.ToInt32(baseSizeText);

Console.WriteLine("What is the height size of your triangle? ");
string heightSizeText = Console.ReadLine();
int heightSize = Convert.ToInt32(heightSizeText);

double area = (baseSize * heightSize) / 2;
Console.WriteLine(area);
