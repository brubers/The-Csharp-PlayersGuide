int[] array = new int[5];

for (int i = 0; i < array.Length; i++)
{
    Console.Write($"Enter element {i + 1}: ");
    array[i] = int.Parse(Console.ReadLine());
}

int[] secondArray = new int[array.Length];

for (int i = 0; i < array.Length; i++)
{
    secondArray[i] = array[i];
}


for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine($"Element {i + 1} of first array: {array[i]}");
    Console.WriteLine($"Element {i + 1} of second array: {secondArray[i]}");
}