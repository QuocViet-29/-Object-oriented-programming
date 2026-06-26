using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    internal class veMayBay
    {
        string soHieu;
        string tenChuyenBay;
        DateTime ngayGio;
        double giaVe;
        bool coChoNgoi;

        public veMayBay()
        {
            soHieu = "VN123";
            tenChuyenBay = "Nha Trang - Ha Noi";
            ngayGio = DateTime.Now;
            giaVe = 500;
            coChoNgoi = false;
        }
        public veMayBay(string soHieu, string tenChuyenBay, DateTime ngayGio, double giaVe, bool coChoNgoi)
        {
            soHieu = "VN123";
            this.tenChuyenBay = tenChuyenBay;
            this.ngayGio = ngayGio;
            giaVe = 500;
            this.coChoNgoi = coChoNgoi;
        }
        public void Nhap()
        {
            Console.Write("Nhap ten chuyen bay:");
            tenChuyenBay = Console.ReadLine();
            Console.Write("Nhap ngay gio:");
            ngayGio = DateTime.Parse(Console.ReadLine());
            Console.Write("Nhap gia ve:");
            giaVe = double.Parse(Console.ReadLine());
            Console.Write("Nhap co cho ngoi:");
            coChoNgoi = bool.Parse(Console.ReadLine());
        }
        public double TinhTien()
        {
            double tong_tien = giaVe + 350;
            if (coChoNgoi)
            {
                tong_tien += 50;
            }
            return tong_tien;

        }
        public void Xuatthongtin()
        {
            Console.WriteLine($"Ten chuyen bay: {tenChuyenBay}");
            Console.WriteLine($"Ngay bay: {ngayGio.ToString("dd/MM/yyyy")}");
            Console.WriteLine($"Tien khach phai tra: {TinhTien()}");
        }

    }
}
