using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discar_Linked_List_in_OOP
{

    //Name: Neo Discar
    //BSIT
    //ACTIVITY 8:  Linked List in OOP
    internal class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public virtual void Display()
        {
            Console.WriteLine("Name: " + Name);
        }
    }

    
    // DERIVED CLASS
 
    class Student : Person
    {
        public Student(string name) : base(name)
        {
        }

        public override void Display()
        {
            Console.WriteLine("Student: " + Name);
        }
    }

   
    // STATIC USER INPUT CLASS
    // WITH EXCEPTION HANDLING
 
    static class UserInput
    {
        public static int GetInteger(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
            }
        }

        public static string GetString(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }
    }

  
    // LINKED LIST HANDLER CLASS

    class LinkedListManager
    {
        private LinkedList<Student> list = new LinkedList<Student>();

        public void Insert()
        {
            string name = UserInput.GetString("Enter name to insert: ");
            list.AddLast(new Student(name));
            Console.WriteLine("Inserted successfully.");
        }

        public void Remove()
        {
            string name = UserInput.GetString("Enter name to remove: ");

            LinkedListNode<Student> current = list.First;

            while (current != null)
            {
                if (current.Value.Name == name)
                {
                    list.Remove(current);
                    Console.WriteLine("Removed successfully.");
                    return;
                }
                current = current.Next;
            }

            Console.WriteLine("Name not found.");
        }

        public void Display()
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Linked list is empty.");
                return;
            }

            Console.WriteLine("\nCurrent List:");

            foreach (Student s in list)
            {
                s.Display();
            }

        }
    }
}


