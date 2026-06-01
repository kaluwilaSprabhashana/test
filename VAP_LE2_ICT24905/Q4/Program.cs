using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first floating point number : ");
            float num1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter second floating point number : ");
            float num2 = float.Parse(Console.ReadLine());
            Console.WriteLine("The sum is : " + (num1 * num2));
            Console.ReadLine();
        }
    }
}
