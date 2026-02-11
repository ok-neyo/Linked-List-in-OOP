using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discar_Linked_List_in_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedListManager manager = new LinkedListManager();

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Insert");
                Console.WriteLine("2. Remove");
                Console.WriteLine("3. Display");
                Console.WriteLine("4. Exit");

                int choice = UserInput.GetInteger("Choose option: ");

                switch (choice)
                {
                    case 1:
                        manager.Insert();
                        break;

                    case 2:
                        manager.Remove();
                        break;

                    case 3:
                        manager.Display();
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
