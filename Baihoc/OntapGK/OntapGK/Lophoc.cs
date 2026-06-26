using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OntapGK
{
    internal class Lophoc
    {
        string tenlh;
        int dssv;
        public void Nhap()
        {
            Console.WriteLine("Nhap ten lop: ");
            tenlh = Console.ReadLine();
            Console.WriteLine("Nhap so luong sinh vien: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Danh sach sinh vien: ");
            while (!int.TryParse(dssv, out dssv) || dssv < 0)
                Console.WriteLine("Nhap lai danh sach sinh vien: ");
        }
        public void InHB ()
        {
            if ()
        }
    }
}
