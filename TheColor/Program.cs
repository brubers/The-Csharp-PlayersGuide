using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheColor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TheColor color1 = new TheColor(69, 69, 69); //funny number
            TheColor color2 = TheColor.Red; // using static property

            Console.WriteLine($"Color1 - R: {color1.R}, G: {color1.G}, B: {color1.B}");
            Console.WriteLine($"Color2 - R: {color2.R}, G: {color2.G}, B: {color2.B}");
        }
    }
}
