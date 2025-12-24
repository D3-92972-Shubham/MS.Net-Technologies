using System;
namespace Assignment1_3
{

    class Student
    {
        // Private data members
        private string name;
        private bool isMen;
        private int age;
        private int std;
        private char div;
        private double marks;

        // Default constructor
        public Student()
        {
        }

        // Parameterized constructor
        public Student(string n, bool g, int a, int s, char d, double m)
        {
            name = n;
            isMen = g;
            age = a;
            std = s;
            div = d;
            marks = m;
        }

        // Accept details
        public void AcceptDetails()
        {
            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            Console.Write("Enter isMen (true/false): ");
            isMen = Convert.ToBoolean(Console.ReadLine());

            Console.Write("Enter Age: ");
            age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Standard: ");
            std = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Division: ");
            div = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter Marks: ");
            marks = Convert.ToDouble(Console.ReadLine());
        }

        // Print details
        public void PrintDetails()
        {
            Console.WriteLine("\nStudent Details");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Gender: " + isMen);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Std: " + std);
            Console.WriteLine("Div: " + div);
            Console.WriteLine("Marks: " + marks);
        }
    }

    class Program
    {
        static void Main()
        {
            Student s = new Student();
            s.AcceptDetails();
            s.PrintDetails();
        }
    }

}
