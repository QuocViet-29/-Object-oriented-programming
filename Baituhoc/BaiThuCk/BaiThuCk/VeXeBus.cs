using BaiThuCk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiThuCk
{
    internal class VeXeBus
    {
        private byte tuyenXe;
        static float GiaSan = 5000;
        protected string DoiTuong;

        public byte TuyenXe { get => tuyenXe; set => tuyenXe = value; }

        public void Nhap()
        {
            Console.Write("Nhap tuyen xe: ");
            while (!byte.TryParse(Console.ReadLine(), out tuyenXe) || TuyenXe < 0)
            {
                Console.Write("Nhap lai tuyen xe: ");
            }
            Console.Write("Nhap doi tuong: ");
            DoiTuong = Console.ReadLine();
        }
        public float TinhGiaVe()
        {
            if (DoiTuong.CompareTo("Hoc sinh") == 0 || DoiTuong.CompareTo("Sinh Vien") == 0)
            {
                return GiaSan;
            }
            else
            {
                return GiaSan * 1.2f;
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Tuyen xe: {0}", TuyenXe);
            Console.WriteLine("Doi tuong: {0}", DoiTuong);
            Console.WriteLine("Gia ve: {0}", TinhGiaVe());
        }
    }
    interface IMuaVeThang
    {
        byte SoThang { get; set; }
        float TinhTienGiam();
    }
    class VeBusLH : VeXeBus, IMuaVeThang
    {
        byte soThang;
        float ChieuDaiTuyen;

        public byte SoThang { get => soThang; set => soThang = value; }
        public float chieuDaiTuyen { get => ChieuDaiTuyen; set => ChieuDaiTuyen = value; }

        public void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so thang: ");
            while (!byte.TryParse(Console.ReadLine(), out soThang) || soThang < 0)
            {
                Console.Write("Nhap lai so thang: ");
            }
            Console.Write("Nhap chieu dai tuyen: ");
            while (!float.TryParse(Console.ReadLine(), out ChieuDaiTuyen) || ChieuDaiTuyen < 0)
            {
                Console.Write("Nhap lai chieu dai tuyen: ");
            }
        }
        public float TinhTienGiam()
        {
            if (soThang >= 3 && chieuDaiTuyen >= 20)
            {
                return 15 / 100 * base.TinhGiaVe();
            }
            else
            {
                return 10 / 100 * base.TinhGiaVe();
            }
        }
        public new float TinhGiaVe()
        {
            return base.TinhGiaVe() - TinhTienGiam();
        }
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine("so thang: {0}", soThang);
            Console.WriteLine("Chieu dai tuyen: {0}", chieuDaiTuyen);
            Console.WriteLine("Tinh gia ve: {0}", TinhGiaVe());
        }
    }
    class DS_VeBus
    {
        List<VeXeBus> ds;
        public void Nhap()
        {
            int n;
            Console.Write("nhap so ve xe: ");
            while (!int.TryParse(Console.ReadLine(), out n) || 3 < n || n > 50)
            {
                Console.Write("nhap lai so ve xe!");
            }
            ds = new List<VeXeBus>(n);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap ve xe thu {0}");
                VeBusLH ve = new VeBusLH();
                ve.Nhap();
                ds.Add(ve);
            }
        }
        public void Xuat()
        {
            foreach (VeXeBus ve in ds)
            {
                ve.Xuat();
                Console.WriteLine();
            }
        }
        public int DemVe()
        {
            float a, b;
            Console.Write("Nhap chieu dai xe tu: ");
            while (!float.TryParse(Console.ReadLine(), out a) || a < 0)
            {
                Console.Write("Nhap lai chieu dai xe tu: ");
            }
            Console.Write("Nhap chieu dai xe den: ");
            while (!float.TryParse(Console.ReadLine(), out b) || b < 0)
            {
                Console.Write("Nhap lai chieu dai xe den: ");
            }
            int count = 0;
            foreach (VeBusLH ve in ds)
            {
                if (ve.chieuDaiTuyen > a && ve.chieuDaiTuyen < b)
                {
                    count++;
                }
            }
            return count;
        }
        public void XoaVe()
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (ds[i].TuyenXe == 1)
                {
                    ds.RemoveAt(i);
                    i--;
                }
            }
        }
        public void Them()
        {
            Console.WriteLine("Nhap thong tin doi tuong can them:");
            VeBusLH ve = new VeBusLH();
            ve.Nhap();
            int p;
            Console.Write("Nhap chieu dai chuyen xe tu: ");
            while (!int.TryParse(Console.ReadLine(), out p) || p < 0)
            {
                Console.Write("Nhap lai chieu dai chuyen xe tu: ");
            }
            if (p < ds.Count)
            {
                ds.Insert(p, ve);
            }
            else
            {
                ds.Add(ve);
            }
        }

    }
}
