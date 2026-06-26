using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTapCK
{
    internal class Program
    {
        //bai 6.1
        static void Bai6_1()
        {
            DS_Xe ds = new DS_Xe();
            ds.Nhap();
            ds.Xuat();
            Console.WriteLine($"So luong xe het han bao hanh la {ds.DemXe()}");
        }
    }
}
