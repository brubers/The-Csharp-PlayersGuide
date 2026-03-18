Console.Title = "The Defense of Consolas";

string stringRow, stringColumn;

Console.Write("Target row? ");
stringRow = Console.ReadLine();

Console.Write("Target column? ");
stringColumn = Console.ReadLine();

int row = Convert.ToInt32(stringRow);
int column = Convert.ToInt32(stringColumn);

Console.WriteLine("Deploy to:");

Console.BackgroundColor = ConsoleColor.Magenta;
Console.ForegroundColor = ConsoleColor.White;

Console.WriteLine($"({row},{column - 1})");
Console.WriteLine($"({row - 1},{column})");
Console.WriteLine($"({row},{column + 1})");
Console.WriteLine($"({row + 1},{column})");

Console.Beep();