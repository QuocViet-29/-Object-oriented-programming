using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace OntapGK_Lab2
{
    class Program
    {
        //Bai2_1
        static void Bai2_1()
        {
            Time p1=new Time();


            Console.Write("Nhap gio, phut, giay: ");
            int h=int.Parse (Console.ReadLine());
            int m=int.Parse(Console.ReadLine());
            int s=int.Parse(Console.ReadLine()); 
            Time p2=new Time(h,m,s);
            Console.WriteLine("Thong tin cua hai doi tuong: ");
            p1.Show();
            p2.Show();

            p1.SetHour(h);
            //p1.Show()

            int sogiay = (p2.GetHour()-p1.GetHour)*3600+(p2.Mi);
        }
        static void Main(string[] args)
        {
            Bai2_1();
        }
    }
}
