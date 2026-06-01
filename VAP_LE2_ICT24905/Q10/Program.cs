using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("ENTER NUMBER 1 :");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("ENTER NUMBER 2 :");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("ENTER NUMBER 3 :");
            int c = Convert.ToInt32(Console.ReadLine());

            int max = a;
            if (b > max)
                max = b;
            if (c > max)
                max = c;



            Console.WriteLine("biggest number = " + max);
            Console.ReadLine();
        }
    }
}
