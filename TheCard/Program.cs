using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheCard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Color[] colors = (Color[])Enum.GetValues(typeof(Color)); // Get all values of Color enum
            Rank[] ranks = (Rank[])Enum.GetValues(typeof(Rank)); // Get all values of Rank enum

            foreach (Color color in colors)
            {
                foreach (Rank rank in ranks)
                {
                    Card card = new Card(rank, color);
                    Console.WriteLine($"The {card.Color} {card.Rank}");
                }
            }
        }
    }
}
