using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_TranQuocViet_65134313
{
    class Program
    {
        static void Bai6_1()
        {
            DS_XeMay ds= new DS_XeMay();
            ds.NhapDS();
            ds.XuatDS();
            Console.WriteLine($"So luong het han bao hanh la {ds.Dem()}");
        }
        static void Main(string[] args)
        {
            Bai6_1();
        }
    }
}
