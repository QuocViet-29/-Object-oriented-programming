using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    internal class PhieuLuuTru
    {
        private static readonly double GIA_SAN = 300; // Giá sàn dùng chung cho tất cả phiếu

        private int soPhong;
        private string hoTenKhach;
        private DateTime ngayDen, ngayDi;
        private int loaiPhong;

        // Phương thức khởi tạo không tham số
        public PhieuLuuTru()
        {
            soPhong = 0;
            hoTenKhach = "";
            ngayDen = DateTime.Now;
            ngayDi = DateTime.Now;
            loaiPhong = 3; // Mặc định loại phòng 3
        }

        // Phương thức khởi tạo có tham số
        public PhieuLuuTru(int soPhong, string hoTenKhach, DateTime ngayDen, DateTime ngayDi, int loaiPhong)
        {
            this.soPhong = soPhong;
            this.hoTenKhach = hoTenKhach;
            this.ngayDen = ngayDen;
            this.ngayDi = ngayDi;
            this.loaiPhong = loaiPhong;
        }

        // Nhập thông tin phiếu lưu trú
        public void Nhap()
        {
            Console.Write("Nhap so phong: ");
            soPhong = int.Parse(Console.ReadLine());

            Console.Write("Nhap ho ten khach: ");
            hoTenKhach = Console.ReadLine();

            Console.Write("Nhap ngay den (yyyy-MM-dd): ");
            ngayDen = DateTime.Parse(Console.ReadLine());

            Console.Write("Nhap ngay di (yyyy-MM-dd): ");
            ngayDi = DateTime.Parse(Console.ReadLine());

            Console.Write("Nhap loai phong (1, 2, 3): ");
            loaiPhong = int.Parse(Console.ReadLine());
        }

        // Tính số ngày ở
        public int SoNgayO()
        {
            int soNgay = (ngayDi - ngayDen).Days;
            return soNgay > 0 ? soNgay : 1; // Nếu ngày đi = ngày đến thì tính là 1 ngày
        }

        // Tính giá phòng theo loại phòng
        public double GiaPhong()
        {
            if (loaiPhong == 1) return 1.5 * GIA_SAN;
            if (loaiPhong == 2) return 1.3 * GIA_SAN;
            return GIA_SAN;
        }

        // Tính tiền phòng
        public double TinhTienPhong()
        {
            return SoNgayO() * GiaPhong();
        }

        // Xuất thông tin phiếu lưu trú
        public void Xuat()
        {
            Console.WriteLine($"So phong: {soPhong}, Ho ten: {hoTenKhach}, So ngay o: {SoNgayO()}, Gia phong: {GiaPhong()}, Tien phong: {TinhTienPhong()}");
        }

        // Toán tử so sánh số ngày ở giữa hai phiếu lưu trú
        public static bool operator <(PhieuLuuTru p1, PhieuLuuTru p2)
        {
            return p1.SoNgayO() < p2.SoNgayO();
        }

        public static bool operator >(PhieuLuuTru p1, PhieuLuuTru p2)
        {
            return p1.SoNgayO() > p2.SoNgayO();
        }

        // Toán tử + để cộng tiền phòng với một số
        public static double operator +(double soTien, PhieuLuuTru p)
        {
            return soTien + p.TinhTienPhong();
        }

        // Kiểm tra phiếu lưu trú có thuộc quý 4 năm 2024 không
        public bool ThuocQuy4Nam2024()
        {
            return (ngayDen.Year == 2024 && ngayDen.Month >= 10 && ngayDen.Month <= 12);
        }
    }
}
