using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PackingInventory
{
    internal class Pack
    {
        private InventoryItem[] _items; // thats how we create a field of type InventoryItem array

        public int MaxCount { get; private set; }
        public double MaxWeight { get; }
        public double MaxVolume { get; }

        public Pack(int maxCount, double maxWeight, double maxVolume)
        {
            MaxCount = maxCount;
            MaxWeight = maxWeight;
            MaxVolume = maxVolume;

            _items = new InventoryItem[maxCount]; // initializing the array with the size of maxCount

        }

        public int CurrentCount { get; private set; }
        public double CurrentWeight { get; private set; }
        public double CurrentVolume { get; private set; }


        public bool Add(InventoryItem item)
        {
            if (CurrentCount >= MaxCount) return false;
            if (CurrentWeight + item.Weight > MaxWeight) return false;
            if (CurrentVolume + item.Volume > MaxVolume) return false; // situation when we cant add the item

            _items[CurrentCount] = item; // adding the item to the array at the index of CurrentCount
            CurrentCount++; // incrementing the CurrentCount so next item goes to the next index
            CurrentWeight += item.Weight; // updating the CurrentWeight
            CurrentVolume += item.Volume; // updating the CurrentVolume 
            return true; // successfully added the item
        }

    }
}
