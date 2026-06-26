using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OntapGK
{
    internal class Sinhvien
    {
        string hoten;
        double dtb;
        byte drl;
        public Sinhvien () //khoi taon khong tham so
        {
            hoten = "Tran Quoc Viet";
            dtb = 8.9;
            drl = 90;
        }
        public Sinhvien (string ma, double ten, int drl)
        {
            this.hoten = hoten;
            this.dtb = dtb;
            this.drl = drl;
        }
        //cap nhat gia tri 
        public void Capnhat()
        {
            Console.WriteLine("Nhap ho ten: ");
            hoten = Console.ReadLine();
            Console.WriteLine("Nhap diem trung binh: ");
            while (!double.TryParse(Console.ReadLine(), out dtb) || dtb <0)
                Console.WriteLine("Nhap lai diem trung binh: ");
            Console.WriteLine("Nhap diem ren luyen: ");
            while (double.TryParse(Console.ReadLine(),out drl) || drl <0)
                Console.WriteLine("Nhap lai diem ren luyen");
        }
    }
}
