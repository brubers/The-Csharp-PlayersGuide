using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinFletchersArrows
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter arrow head type (Steel, Wood, Obsidian):");
            string arrowHead = Console.ReadLine();
            Console.WriteLine("Enter fletching type (Plastic, TurkeyFeathers, GooseFeathers):");
            string fletching = Console.ReadLine();
            Console.WriteLine("Enter shaft length (in cm, between 60 and 100):");
            int shaftLength = int.Parse(Console.ReadLine());

            Arrow arrow = new Arrow(arrowHead, fletching, shaftLength);
            
            float result = arrow.GetCost();

            Console.WriteLine($"Your arrow costs {result}");
        }

    }
}
