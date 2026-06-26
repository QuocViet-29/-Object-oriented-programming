using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Method(out int a, ref int b)
        {
            a = 1;b = a + 2;

        }
        static void Main(string[] args)
        {
            int x = 2, y = 5;
            Method(out x, ref y);
            Console.Write("({0},{1})", x, y);
            Console.ReadKey();
        }
    }
}
