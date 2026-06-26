using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            //     Vi du ve class
            //    Animal dog = new Animal();
            //dog.chieucao = 100;
            //    dog.cannang = 20;
            //    dog.Info();

            //    Console.ReadKey();

            //khoi tao co tham so
            Cat catblack = new Cat();
            catblack.Info();

            //khoi tao khong tham so
            Cat CatWhite=new Cat(1200,300);
            CatWhite.Info(); 

        }
    }
}
