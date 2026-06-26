using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitest
{
    class HocVien
    {
        public string MaHocVien { get; set; }
        public string HoTen { get; set; }
        public string LopHoc { get; set; }
        public int SoTietHoc { get; set; }
        private const int HocPhiMotTiet = 100;

        public HocVien() { }

        public HocVien(string maHocVien, string hoTen, string lopHoc, int soTietHoc)
        {
            MaHocVien = maHocVien;
            HoTen = hoTen;
            LopHoc = lopHoc;
            SoTietHoc = soTietHoc;
        }

        public void NhapThongTin()
        {
            Console.Write("Nhập mã học viên: ");
            MaHocVien = Console.ReadLine();
            Console.Write("Nhập họ tên học viên: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhập lớp học (A, B, C): ");
            LopHoc = Console.ReadLine();
            Console.Write("Nhập số tiết học: ");
            SoTietHoc = int.Parse(Console.ReadLine());
        }

        public double TinhTienHocPhi()
        {
            double tienHocPhi = SoTietHoc * HocPhiMotTiet;
            double tienGiam = 0;

            if (SoTietHoc > 50)
            {
                tienGiam = 0.10 * tienHocPhi;
            }
            else if (SoTietHoc > 30)
            {
                tienGiam = 0.07 * tienHocPhi;
            }

            return tienHocPhi - tienGiam;
        }

        public void XuatThongTin()
        {
            Console.WriteLine($"Tên học viên: {HoTen}, Lớp học: {LopHoc}, Số tiết: {SoTietHoc}, Tiền học phí: {TinhTienHocPhi():C}");
        }

        public static bool operator >(HocVien hv1, HocVien hv2)
        {
            return hv1.SoTietHoc > hv2.SoTietHoc;
        }

        public static bool operator <(HocVien hv1, HocVien hv2)
        {
            return hv1.SoTietHoc < hv2.SoTietHoc;
        }

        public static double operator +(HocVien hv, double amount)
        {
            return hv.TinhTienHocPhi() + amount;
        }
    }

    }

