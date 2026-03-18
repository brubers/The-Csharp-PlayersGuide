using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThePoint
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(2, 3);
            Point p2 = new Point(-4, 0);

            Console.WriteLine($"Point 1: ({p1.X}, {p1.Y})");
            Console.WriteLine($"Point 2: ({p2.X}, {p2.Y})"); 
        }
    }
}
