using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheColor
{
    internal class TheColor
    {
        public byte R { get; }
        public byte G { get; }
        public byte B { get; } // im using byte because the values are from 0 to 255

        public TheColor(byte r, byte g, byte b)// constructor
        {
            R = r;
            G = g;
            B = b;
        }

        public static TheColor White {get;} = new TheColor(255, 255, 255); // static property is shared among all instances of the class
        public static TheColor Black {get;} = new TheColor(0, 0, 0); // so it won't be recreated every time a new instance is created
        public static TheColor Red { get;} = new TheColor(255, 0, 0);
        public static TheColor Orange { get;} = new TheColor(255, 165, 0);
        public static TheColor Yellow { get;} = new TheColor(255, 255, 0);
        public static TheColor Green { get;} = new TheColor(0, 128, 0);
        public static TheColor Blue { get;} = new TheColor(0, 0, 255);
        public static TheColor Purple { get;} = new TheColor(128, 0, 128);


    }
}
