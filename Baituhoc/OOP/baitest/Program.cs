using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập số lượng học viên (2 < n < 30): ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 2 || n >= 30)
            {
                Console.WriteLine("Số lượng học viên không hợp lệ.");
                return;
            }

            List<HocVien> danhSachHocVien = new List<HocVien>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhập thông tin cho học viên thứ {i + 1}:");
                HocVien hocVien = new HocVien();
                hocVien.NhapThongTin();
                danhSachHocVien.Add(hocVien);
            }

            danhSachHocVien.Sort((hv1, hv2) => hv1.SoTietHoc.CompareTo(hv2.SoTietHoc));

            Console.WriteLine("Danh sách học viên theo thứ tự tăng dần số tiết học:");
            foreach (var hocVien in danhSachHocVien)
            {
                hocVien.XuatThongTin();
            }

            double tongHocPhi = 0;
            foreach (var hocVien in danhSachHocVien)
            {
                tongHocPhi += hocVien.TinhTienHocPhi();
            }

            Console.WriteLine($"Tổng tiền học phí của tất cả học viên: {tongHocPhi:C}");
        }
    }
}
