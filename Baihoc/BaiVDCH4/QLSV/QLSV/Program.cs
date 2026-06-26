using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV
{
    class Program
    {
        static void Main(string[] args)
        {
            Sinhvien sv=new Sinhvien();
            sv.Nhap();
            Console.WriteLine("Diem trung binh: {0}", sv.TinhTBC());
            Console.WriteLine($"TB TL: {sv.TinhTBTL()}");
            if (sv.XetTN())
                Console.WriteLine("Du dieu kien tot nghiep");
            else
                Console.WriteLine("Khong du dieu kien tot nghiep");
            Console.ReadKey();


        }
    }
}
