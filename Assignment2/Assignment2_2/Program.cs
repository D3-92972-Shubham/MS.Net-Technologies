namespace Assignment2_2
{
    using System;

    struct Student
    {
        private string name;
        private bool isMen;
        private int age;
        private int std;
        private char div;
        private double marks;

        public Student(string name, bool isMen, int age, int std, char div, double marks)
        {
            this.name = name;
            this.isMen = isMen;
            this.age = age;
            this.std = std;
            this.div = div;
            this.marks = marks;
        }

        public void SetName(string name) { this.name = name; }
        public string GetName() { return name; }

        public void SetGender(bool gender) { this.isMen = gender; }
        public bool GetGender() { return isMen; }

        public void SetAge(int age) { this.age = age; }
        public int GetAge() { return age; }

        public void SetStd(int std) { this.std = std; }
        public int GetStd() { return std; }

        public void SetDiv(char div) { this.div = div; }
        public char GetDiv() { return div; }

        public void SetMarks(double marks) { this.marks = marks; }
        public double GetMarks() { return marks; }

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
