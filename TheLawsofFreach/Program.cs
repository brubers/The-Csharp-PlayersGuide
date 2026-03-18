int[] array = new int[] { 4, 51, -7, 13, -99, 15, -8, 45, 90 };


int currentMin = int.MaxValue; // Initialize to the largest possible integer
foreach (int number in array) // foreach loop to iterate through each element in the array
{
    if (number < currentMin) 
    {
        currentMin = number; // Update currentMin if a smaller number is found
    }
}

Console.WriteLine(currentMin);