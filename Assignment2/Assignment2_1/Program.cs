using System;
namespace Assignment2_1
{


    abstract class Emp
    {
        public int Id { get; set; }
        public double Salary { get; set; }

        public virtual double CalcIncome()
        {
            return Salary;
        }

        public abstract void DoWork();
    }

    static class EmpUtil
    {
        public static double CalcTotalExpenses(Emp[] emps)
        {
            double total = 0;
            foreach (Emp e in emps)
                total = total + e.CalcIncome();
            return total;
        }
    }

    class Labor : Emp
    {
        public int Hours { get; set; }
        public double Rate { get; set; }

        public override double CalcIncome()
        {
            return Hours * Rate;
        }

        public override void DoWork()
        {
            Console.WriteLine("Labor: Physical Work");
        }
    }

    class Manager : Emp
    {
        public double Bonus { get; set; }

        public override double CalcIncome()
        {
            return Salary + Bonus;
        }

        public override void DoWork()
        {
            Console.WriteLine("Manager: Management Work");
        }
    }

    class Salesman : Emp
    {
        public double Commission { get; set; }

        public override double CalcIncome()
        {
            return Salary + Commission;
        }

        public override void DoWork()
        {
            Console.WriteLine("Salesman: Sales Work");
        }
    }

    class Clerk : Emp
    {
        public override void DoWork()
        {
            Console.WriteLine("Clerk: Clerical Work");
        }
    }

    class Program
    {
        static void Main()
        {
            Emp[] emps =
            {
                new Labor { Id = 1, Hours = 100, Rate = 20 },
                new Manager { Id = 2, Salary = 10000, Bonus = 2000 },
                new Salesman { Id = 3, Salary = 5000, Commission = 1500 },
                new Clerk { Id = 4, Salary = 3000 }
            };

            double total = EmpUtil.CalcTotalExpenses(emps);
            Console.WriteLine("Total Salary Expense: " + total);
        }
    }


}
