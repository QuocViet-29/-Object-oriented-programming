using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_TranQuocViet_65134313
{
    internal abstract class XeMay
    {
        protected string BienSo;
        protected int NamDangKy;

        public XeMay()
        {
            BienSo = "79TA02576";
            NamDangKy = 0;
        }
        public XeMay(string BienSo, int NamDangKy)
        {
            this.BienSo = BienSo;
            this.NamDangKy = NamDangKy;
        }

        //nhap da hinh
        public virtual void Nhap()
        {
            Console.Write("Nhap bien so: ");
            BienSo = Console.ReadLine();
            Console.Write("Nhap nam dang ky: ");
            while (!int.TryParse(Console.ReadLine(), out NamDangKy))
            {
                Console.Write("Nhap lai nam dang ky: ");
            }
        }

        //phuongthuctruutuong tinh thoi han bao hanh
        public abstract int TinhBH();

        //xuat 
        public void Xuat()
        {
            Console.WriteLine("Bien so: {0}", BienSo);
            Console.WriteLine("Nam dang ky: {0}", NamDangKy);
            Console.WriteLine("Thoi gian bao hanh: {0}", TinhBH());
        }
    }

    //lop dan xuat
    class XeDien:XeMay
    {
        float pin;
        //khoitao
        public XeDien() : base()
        {
            pin = 12.7f;
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong pin: ");
            while (!float.TryParse(Console.ReadLine(), out pin))
            {
                Console.Write("Nhap lai dung luong pin: ");
            }
        }
        public override int TinhBH()
        {
            return NamDangKy+3;
        }
    }

    //lop dan xuat
    class XeXang : XeMay
    {
        float dungTich;
        //khoitao
        public XeXang() : base()
        {
            dungTich = 125;
        }

        public XeXang(string BienSo, int NamDangKy, float dungTich) : base(BienSo, NamDangKy)
        {
            this.dungTich = dungTich;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung tich: ");
            while (!float.TryParse(Console.ReadLine(), out dungTich))
            {
                Console.Write("Nhap lai dung tich: ");
            }
        }
        public override int TinhBH()
        {
            return NamDangKy + 2;
        }
    }
    class DS_XeMay
    {
        List<XeMay> ls;

        //nhap
        public void NhapDS()
        {
            ls = new List<XeMay>();
            Console.Write("Nhap so luong xe may: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n<=1 || n>=20)
            {
                Console.Write("Nhap lai so luong xe may: ");
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Xe {0}:", i + 1);
                Console.Write("Chon loai xe (1.Xe dien, 2.Xe xang): ");
                int chon;
                while (!int.TryParse(Console.ReadLine(), out chon) || (chon != 1 && chon != 2))
                {
                    Console.Write("Nhap lai loai xe: ");
                }
                XeMay xe;
                if (chon == 1)
                {
                    xe = new XeDien();
                }
                else
                {
                    xe = new XeXang();
                }
                xe.Nhap();
                ls.Add(xe);
            }
        }

        //xuat danh sach
        public void XuatDS()
        {
            Console.WriteLine("Danh sach xe may:");
            foreach (XeMay xe in ls)
            {
                xe.Xuat();
                Console.WriteLine();
            }
        }

        //dem
        public int Dem ()
        {
            int c = 0;
            foreach (var xe in ls)
            {
                if (DateTime.Now.Year > xe.TinhBH())
                {
                    c++;
                }
            }
            return c;

        }
    }

}
