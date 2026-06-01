using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number : ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the second number : ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the third number : ");
            double num3 = Convert.ToDouble(Console.ReadLine());
            double avg = (num1 + num2 + num3) / 3;
            Console.WriteLine("The average is " + Math.Round(avg, 2));
            Console.ReadLine();
        }
    }
}
