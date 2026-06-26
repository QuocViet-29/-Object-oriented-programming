using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OnTapCK
{
    internal abstract class XeMay
    {
        protected string BienSo;
        protected int NamDangKy;

        public  XeMay()
        {
            BienSo = "79TA02576";
            NamDangKy = 2023;
        }
        public XeMay (string BienSo, int NamDangKy)
        {
            this.BienSo = BienSo;
            this.NamDangKy = NamDangKy;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap bien so: ");
            BienSo = Console.ReadLine();
            Console.Write("Nhap nam dang ky: ");
            while(!int.TryParse(Console.ReadLine(),out NamDangKy) || NamDangKy <= 0)
            {
                Console.Write("Nhap lai nam dang ky: ");
            }
        }
        public abstract int ThoiHanBaoHanh();
        
        public virtual void Xuat()
        {
            Console.WriteLine("Bien so xe: {0}", BienSo);
            Console.WriteLine("Nam dang ky: {0}", NamDangKy);
        }
    }
    class XeDien : XeMay
    {
        private float DungLuongPin;
        public XeDien() : base()
        {
            DungLuongPin = 1.5f;
        }
        public XeDien(string BienSo, int NamDangKi, float DungLuongPin) : base(BienSo, NamDangKi)
        {
            this.DungLuongPin = DungLuongPin;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong pin: ");
            while (!float.TryParse(Console.ReadLine(),out DungLuongPin) || DungLuongPin < 0)
                Console.Write("Nhap lai dung luong pin: ");
            
        }
        public override int ThoiHanBaoHanh()
        {
            return NamDangKy + 3;
        }
    }
    class XeXang : XeMay
    {
        private float DungTichBinhXang;

        public XeXang() : base()
        {
            DungTichBinhXang = 50;
        }
        public XeXang(string BienSo, int NamDangKy, float DungTichBinhXang) : base(BienSo, NamDangKy)
        {
            this.DungTichBinhXang = DungTichBinhXang;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung tich binh xang: ");
            while(!float.TryParse(Console.ReadLine(),out DungTichBinhXang) || DungTichBinhXang < 0)
            {
                Console.Write("NHap lai dung tich binh xang: ");
            }
        }
        public override int ThoiHanBaoHanh()
        {
            return NamDangKy + 2;
        }
    }
    class DS_Xe
    {
         List<XeMay> ds;
        int n;
        public void Nhap()
        {
            Console.Write("Nhap so luong xe: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.WriteLine("Nhap lai so luong xe: ");
            ds = new List<XeMay>(n);
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap thong tin xe thu {0}", i + 1);
                Console.Write("Nhap loai xe (1: Xe dien, 2: Xe xang): ");
                int LoaiXe = int.Parse(Console.ReadLine());
                XeMay xe;
                if (LoaiXe == 1)
                {
                    xe = new XeDien();
                }
                else
                {
                    xe = new XeXang();
                }
                xe.Nhap();
                ds.Add(xe);
            }
        }
        public void Xuat()
        {
            foreach(XeMay xe in ds)
            {
                xe.Xuat();
                Console.WriteLine("Thoi han bao hanh: {0}", xe.ThoiHanBaoHanh());
            }
        }
        public int DemXe()
        {
            int count = 0;
            foreach(XeMay xe in ds)
            {
                if (DateTime.Now.Year > xe.ThoiHanBaoHanh())
                {
                    count++;
                }
            }
            return count;
        }
    }
}
