using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TuanHocSo
{
    internal class CanBo
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }

        public virtual double TinhLuong()
        {
            return 0; // Mặc định trả về 0, sẽ được ghi đè ở các lớp con
        }

        public virtual void NhapThongTin()
        {
            Console.Write("Ma so: ");
            MaSo = Console.ReadLine();
            Console.Write("Ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Gioi tinh: ");
            GioiTinh = Console.ReadLine();
        }

        public virtual void InThongTin()
        {
            Console.WriteLine($"Ma so: {MaSo}");
            Console.WriteLine($"Ho ten: {HoTen}");
            Console.WriteLine($"Gioi tinh: {GioiTinh}");
        }
    }
    internal class GiaoVien : CanBo
    {
        public int SoTietGiang { get; set; }
        public double TienThueLaoMotTiet { get; set; }

        public override double TinhLuong()
        {
            return SoTietGiang * TienThueLaoMotTiet;
        }

        public override void NhapThongTin()
        {
            base.NhapThongTin();

            // Nhập số tiết giảng
            while (true)
            {
                Console.Write("So tiet giang: ");
                if (int.TryParse(Console.ReadLine(), out int soTiet) && soTiet >= 0)
                {
                    SoTietGiang = soTiet;
                    break;
                }
                else
                {
                    Console.WriteLine("So tiet giang khong hop le. Vui long nhap lai.");
                }
            }

            // Nhập tiền thù lao một tiết
            while (true)
            {
                Console.Write("Tien thu lao mot tiet: ");
                if (double.TryParse(Console.ReadLine(), out double tienThueLao) && tienThueLao >= 0)
                {
                    TienThueLaoMotTiet = tienThueLao;
                    break;
                }
                else
                {
                    Console.WriteLine("Tien thu lao mot tiet khong hop le. Vui long nhap lai.");
                }
            }
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Tien luong: {TinhLuong()}");
        }
    }
    internal class NhanVienHanhChinh : CanBo
    {
        public int SoNgayCong { get; set; }
        public double LuongThang { get; set; }

        public override double TinhLuong()
        {
            return SoNgayCong * LuongThang / 26;
        }

        public override void NhapThongTin()
        {
            base.NhapThongTin();

            // Nhập số ngày công
            while (true)
            {
                Console.Write("So ngay cong: ");
                if (int.TryParse(Console.ReadLine(), out int ngayCong) && ngayCong >= 0)
                {
                    SoNgayCong = ngayCong;
                    break;
                }
                else
                {
                    Console.WriteLine("So ngay cong khong hop le. Vui long nhap lai.");
                }
            }

            // Nhập lương tháng
            while (true)
            {
                Console.Write("Luong thang: ");
                if (double.TryParse(Console.ReadLine(), out double luongThang) && luongThang >= 0)
                {
                    LuongThang = luongThang;
                    break;
                }
                else
                {
                    Console.WriteLine("Luong thang khong hop le. Vui long nhap lai.");
                }
            }
        }

        public override void InThongTin()
        {
            base.InThongTin();
            Console.WriteLine($"Tien luong: {TinhLuong()}");
        }
    }
}
