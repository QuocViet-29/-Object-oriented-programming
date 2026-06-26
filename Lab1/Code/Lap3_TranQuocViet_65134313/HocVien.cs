using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    class HocVien
    {
        public string MaHV { get; set; }
        public string HoTen { get; set; }
        public char Lop { get; set; } // A, B, C
        public int SoTiet { get; set; }
        private static readonly int HocPhiMotTiet = 100;

        public HocVien() { }

        public HocVien(string ma, string ten, char lop, int tiet)
        {
            MaHV = ma;
            HoTen = ten;
            Lop = lop;
            SoTiet = tiet;
        }

        public void Nhap()
        {
            Console.Write("Nhao ma hoc vien: ");
            MaHV = Console.ReadLine();
            Console.Write("Nhap ho ten hoc vien: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap lop hoc (A/B/C): ");
            Lop = char.Parse(Console.ReadLine().ToUpper());
            Console.Write("Nhap so tiet hoc: ");
            SoTiet = int.Parse(Console.ReadLine());
        }

        public int TinhTienHocPhi()
        {
            int tongTien = SoTiet * HocPhiMotTiet;
            double giamGia = 0;

            if (SoTiet > 50)
                giamGia = 0.1 * tongTien;
            else if (SoTiet > 30)
                giamGia = 0.07 * tongTien;

            return (int)(tongTien - giamGia);
        }

        public void Xuat()
        {
            Console.WriteLine($"{HoTen} - Lop {Lop} - {SoTiet} tiet - Hoc phi: {TinhTienHocPhi()} VND");
        }

        public static bool operator >(HocVien a, HocVien b)
        {
            return a.SoTiet > b.SoTiet;
        }

        public static bool operator <(HocVien a, HocVien b)
        {
            return a.SoTiet < b.SoTiet;
        }

        public static int operator +(int so, HocVien hv)
        {
            return so + hv.TinhTienHocPhi();
        }
    }
}
