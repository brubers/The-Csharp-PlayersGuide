using System.ComponentModel.Design;

string x, y;

Console.WriteLine("Enter the X coordinate:");
x = Console.ReadLine();
int xCoordinate = Convert.ToInt32(x);

Console.WriteLine("Enter the Y coordinate:");
y = Console.ReadLine();
int yCoordinate = Convert.ToInt32(y);

if (xCoordinate == 0 && yCoordinate == 0)
{
    Console.WriteLine("The enemy is here!");
}
else if (xCoordinate < 0 && yCoordinate > 0)
{
    Console.WriteLine("The enemy is to the Northwest.");
}
else if (xCoordinate == 0 && yCoordinate > 0)
{
    Console.WriteLine("The enemy is to the North.");
}
else if (xCoordinate > 0 && yCoordinate > 0)
{
    Console.WriteLine("The enemy is to the Northeast.");
}
else if (xCoordinate < 0 && yCoordinate == 0)
{
    Console.WriteLine("The enemy is to the West.");
}
else if (xCoordinate > 0 && yCoordinate == 0)
{
    Console.WriteLine("The enemy is to the East.");
}
else if (xCoordinate < 0 && yCoordinate < 0)
{
    Console.WriteLine("The enemy is to the Southwest.");
}
else if (xCoordinate == 0 && yCoordinate < 0)
{
    Console.WriteLine("The enemy is to the South.");
}
else if (xCoordinate > 0 && yCoordinate < 0)
{
    Console.WriteLine("The enemy is to the Southeast.");
}
else
{
     Console.WriteLine("Error: Invalid coordinates.");
}
