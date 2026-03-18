using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheCard
{
    internal class Card
    {
        public Color Color { get; } // get only property
        public Rank Rank { get; }

        public Card(Rank Rank, Color Color)
        {
            this.Color = Color;
            this.Rank = Rank;
        }

        public string IsNumberOrSymbol()
        {
            if ((int)Rank < 10)
            {
                return "Number";
            }
            else
            {
                return "Symbol";
            }
        }

    }
    enum Color
    {
        Red,
        Green,
        Blue,
        Yellow
    }

    enum Rank
    {
        One,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Dollar,
        Percent,
        Caret,
        Ampersand

    }
}
