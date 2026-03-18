using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLockedDoor
{
    internal class Door
    {
        public bool locked, closed, open;
        public int passcode;

        public Door(int passcode)
        {
            this.passcode = passcode;
            locked = false;
            closed = false;
            open = true;
        }

        public void Open(int passcode)
        {
            Console.WriteLine("You try to open the door.");

            if (open)
            {
                Console.WriteLine("The door is already open.");
            }
            else if (locked)
            {
                Console.WriteLine("Guess the passcode: ");
                int triedPasscode = int.Parse(Console.ReadLine());

                if (triedPasscode == passcode)
                {
                    locked = false;
                    closed = false;
                    open = true;
                    Console.WriteLine("You unlock and open the door.");
                }
                else
                    Console.WriteLine("Wrong passcode. The door keeps locked.");
            }
            else if (closed)
            {
                closed = false;
                open = true;
                Console.WriteLine("You open the door.");
            }
        }
        public void Close()
        {

            Console.WriteLine("You try to close the door.");

            if (closed)
            {
                Console.WriteLine("The door is already closed.");
            }
            else if (open)
            {
                open = false;
                closed = true;
                Console.WriteLine("You close the door.");
            }
        }
        public void Lock()
        {

            Console.WriteLine("You try to lock the door.");

            if (locked)
            {
                Console.WriteLine("The door is already locked.");
            }
            else if (open)
            {
                Console.WriteLine("You can't lock an open door.");
            }
            else if (closed)
            {
                Console.WriteLine("You lock the door.");
                locked = true;
            }
        }

        public int SetPasscode(int passcode)
        {
            Console.WriteLine("Write the current passcode: ");
            int currentPasscode = int.Parse(Console.ReadLine());
            if (currentPasscode == passcode)
            {
                Console.WriteLine("Write the new passcode: ");
                int newPasscode = int.Parse(Console.ReadLine());
                Console.WriteLine("Passcode changed successfully.");
                return newPasscode;
            }
            else
            {
                Console.WriteLine("Wrong passcode. Passcode change failed.");
                return passcode;
            }
        }

    }
}
