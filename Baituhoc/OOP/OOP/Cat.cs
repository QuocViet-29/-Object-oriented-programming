using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    class Cat
    {
        public double chieucao;
        public double cannang;

        public Cat()
        {
            chieucao = 100;
            cannang = 200;
        }
        public Cat (double x, double y)
        {
            chieucao = x;
            cannang = y;
        }
        public void Info()
        {
            Console.WriteLine("Chieu cao: {0} \t Can nang: {1}", chieucao, cannang);
        }
    }
}
