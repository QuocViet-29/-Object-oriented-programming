using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_TranQuocViet_65134313
{
    internal class VeXeBus
    {
        protected byte tuyenXe;
        static int giaSan = 5000;
        protected string doiTuong;

        //nhap
        public void Nhap()
        {
            Console.Write("Nhap tuyen xe: ");
            while (!byte.TryParse(Console.ReadLine(), out tuyenXe))
                Console.Write("Nhap lai tuyen xe: ");
            Console.Write("Nhap gia san: ");
            while (!int.TryParse(Console.ReadLine(), out giaSan))
                Console.Write("Nhap lai gia san: ");
            Console.Write("Nhap doi tuong: ");
            doiTuong = Console.ReadLine();
        }
        //tinh gia ve
        public float TinhGiaVe()

        {
            if (doiTuong.CompareTo("hoc sinh") == 0 || doiTuong.CompareTo("sinh vien") == 0)
                return giaSan;
            else return (float)(giaSan * 1.2);

        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine($"Tuyen xe: {tuyenXe}");
            Console.WriteLine($"Doi tuong: {doiTuong}");
            Console.WriteLine($"Gia san: {giaSan}");
            Console.WriteLine($"Gia ve: {TinhGiaVe()}");
        }


    }
    //khai bao giao dien
    interface IMuaVeThang
    {
        byte SoThang { get; set; } //dong goi thuoc tinh
        float TinhTienGiam();
    }

    class VeBusLH : VeXeBus, IMuaVeThang
    {
        byte soThang;
        float chieuDaiTuyen;
        public byte SoThang { get => soThang; set => soThang = value; }
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap chieu dai tuyen: ");
            while (!float.TryParse(Console.ReadLine(), out chieuDaiTuyen))
                Console.Write("Nhap lai chieu dai tuyen: ");
            Console.Write("Nhap so thang: ");
            while (!byte.TryParse(Console.ReadLine(), out soThang))
                Console.Write("Nhap lai so thang: ");
        }
        //tinh tien giam: cai dat cho phuong thuc o interface
        public float TinhTienGiam()
        {
            if (soThang >= 3 && chieuDaiTuyen >= 20)
                return 15 / 100 * base.TinhGiaVe();
            else return 10 / 100 * base.TinhGiaVe();
        }
        //tinh gia ve
        public new float TinhGiaVe()
        {
            return base.TinhGiaVe() - TinhTienGiam();
        }
        //Xuat
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Chieu dai tuyen: {chieuDaiTuyen}");
            Console.WriteLine($"So thang: {soThang}");
            Console.WriteLine($"Gia ve sau khi giam: {TinhGiaVe()}");
        }
    }
    class VeBusThang : VeXeBus, IMuaVeThang
    {
        byte soThang;
        public byte SoThang { get => soThang; set => soThang = value; }
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so thang: ");
            while (!byte.TryParse(Console.ReadLine(), out soThang))
                Console.Write("Nhap lai so thang: ");
        }
        //tinh tien giam: cai dat cho phuong thuc o interface
        public float TinhTienGiam()
        {
            if (soThang >= 3)
                return 10 / 100 * base.TinhGiaVe();
            else return 0;
        }
        //tinh gia ve
        public new float TinhGiaVe()
        {
            return base.TinhGiaVe() - TinhTienGiam();
        }
        //Xuat
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"So thang: {soThang}");
            Console.WriteLine($"Gia ve sau khi giam: {TinhGiaVe()}");
        }
    }
}
