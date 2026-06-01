using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first integer : ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second integer : ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("The sum is : " + (num1 + num2));
            Console.ReadLine();
        }
    }
}
