using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PackingInventory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pack pack = new Pack(5, 15, 25);

            while (true)
            {
                Console.WriteLine("Welcome to the Packing Inventory System!");
                Console.WriteLine($"Your pack can hold up to {pack.MaxCount} items, {pack.MaxWeight} weight, and {pack.MaxVolume} volume.");
                Console.WriteLine($"Current pack status: {pack.CurrentCount} items, {pack.CurrentWeight} weight, {pack.CurrentVolume} volume.");

                Console.WriteLine("Choose an item to add to your pack:");
                Console.WriteLine("1. Arrow (Weight: 0.1, Volume: 0.05)");
                Console.WriteLine("2. Bow (Weight: 1, Volume: 4)");
                Console.WriteLine("3. Rope (Weight: 1, Volume: 1.5)");
                Console.WriteLine("4. Water (Weight: 2, Volume: 3)");
                Console.WriteLine("5. Food (Weight: 1, Volume: 0.5)");
                Console.WriteLine("6. Sword (Weight: 5, Volume: 3)");
                int choice = int.Parse(Console.ReadLine());

                InventoryItem newItem = null;

                if (choice == 1)
                {
                    newItem = new Arrow();
                }
                else if (choice == 2)
                {
                    newItem = new Bow();
                }
                else if (choice == 3)
                {
                    newItem = new Rope();
                }
                else if (choice == 4)
                {
                    newItem = new Water();
                }
                else if (choice == 5)
                {
                    newItem = new Food();
                }
                else if (choice == 6)
                {
                    newItem = new Sword();
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }

                if (pack.Add(newItem))
                {
                    Console.WriteLine("Item added successfully!");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Cannot add item. Pack limits exceeded.");
                    Console.WriteLine();
                }

            }
        }
    }
}
