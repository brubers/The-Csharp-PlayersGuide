using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThePoint
{
    internal class Point
    {
        private double x, y; // Private fields

        public Point(double x, double y) // Constructor
        {
            this.x = x;
            this.y = y;
        }

        //pararmeterless constructor that creates a point at the origin (0,0)
        public Point() : this(0, 0) { }

        public double X // Public property for x
        {
            get { return x; }
        }
        public double Y // Public property for y
        {
            get { return y; }
        }

    }
}
