using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinFletchersArrows
{
    internal class Arrow
    {
        public string ArrowHead { get; }
        public string Fletching { get; }
        public int ShaftLength { get; }


        public Arrow(string arrowHead, string fletching, int shaftLength)
        {
            ArrowHead = arrowHead;
            Fletching = fletching;
            ShaftLength = shaftLength;
        }


        // method to calculate cost
        public float GetCost()
        {
            float cost = 0;
            switch (ArrowHead)
            {
                case "Steel":
                    cost += 10;
                    break;
                case "Wood":
                    cost += 3;
                    break;
                case "Obsidian":
                    cost += 5;
                    break;
            }
            switch (Fletching)
            {
                case "Plastic":
                    cost += 10;
                    break;
                case "TurkeyFeathers":
                    cost += 5;
                    break;
                case "GooseFeathers":
                    cost += 3;
                    break;
            }
            cost += ShaftLength * 0.05f;
            return cost;
        }


        // enums
        enum ArrowHeadType { Steel, Wood, Obsidian }
        enum FletchingType { Plastic, TurkeyFeathers, GooseFeathers }
        }
}
