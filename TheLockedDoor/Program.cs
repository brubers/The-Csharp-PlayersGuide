using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLockedDoor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to The Locked Door!");
            Console.WriteLine("Please set a passcode for the door (an integer):");
            int setPasscode = int.Parse(Console.ReadLine());

            Door door = new Door(setPasscode);

            Console.Clear();

            Console.WriteLine("Do you want to change the passcode? (yes/no)");
            string response = Console.ReadLine().ToLower();
            if (response == "yes")
            {
                setPasscode = door.SetPasscode(setPasscode);
            }

            door.Open(setPasscode);
            door.Close();
            door.Open(setPasscode);
            door.Close();
            door.Lock();
            door.Open(setPasscode);

        }
    }
}
