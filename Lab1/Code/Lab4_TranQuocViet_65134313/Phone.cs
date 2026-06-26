using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_TranQuocViet_65134313
{
    internal class Phone
    {
        protected string maso, nhanhieu;
        protected float gianhap;
        protected int namsx;

        public float Gianhap { get => gianhap; set => gianhap = value; }
        public int Namsx { get => namsx; set => namsx = value; }

        //khoi tao
        public Phone(string ma = "ipX", string hieu = "Iphone", float gia = 7.5f, int nam = 2020)
        {
            maso = ma;
            nhanhieu = hieu;
            gianhap = gia;
            namsx = nam;
        }
        //nhap
        public void Nhap()
        {
            Console.Write("Nhap ma so: ");
            maso = Console.ReadLine();
            Console.Write("Nhap nhanhieu: ");
            nhanhieu = Console.ReadLine();
            Console.Write("Nhap gia nhap: ");
            while (!float.TryParse(Console.ReadLine(), out gianhap) || gianhap <= 0)
            {
                Console.Write("Nhap lai gia nhap: ");
            }
            Console.Write("Nhap nam san xuat: ");
            while (!int.TryParse(Console.ReadLine(), out namsx))
            {
                Console.Write("Nhap lai nam san xuat: ");
            }
        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine("Ma so: {0}", maso);
            Console.WriteLine("Nha san xuat: {0}", nhanhieu);
            Console.WriteLine("Gia nhap: {0}", gianhap);
            Console.WriteLine("Nam san xuat: {0}", namsx);
        }
        //tinh thue
        public float TinhThue()
        {
            if (nhanhieu.CompareTo("Iphone") == 0)
            {
                return gianhap * 10 / 100;
            }
            else
            {
                return gianhap * 5 / 100;
            }
        }
    }
    class DTTM : Phone
    {
        int dungluong;

        //khoitao
        public DTTM(string ma = "ipX", string hieu = "Iphone", float gia = 7.5f, int nam = 2020, int dl = 4) : base(ma, hieu, gia, nam)
        {
            dungluong = dl;
        }

        //nhap co che dinh nghia lai
        public new void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap dung luong: ");
            while (!int.TryParse(Console.ReadLine(), out dungluong) || dungluong <= 0)
            {
                Console.Write("Nhap lai dung luong: ");
            }
        }

        //xuat 
        public new void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"\t{dungluong}\t{TinhGiaBan()}");
        }
        public float TinhGiaBan()
        {
            if (dungluong >= 128)
            {
                return gianhap + 20 / 100 * gianhap + TinhThue();
            }
            else if (dungluong > 16)
            {
                return gianhap + 10 / 100 * gianhap + TinhThue();
            }
            else
            {
                return gianhap + 5 / 100 * gianhap + TinhThue();
            }
        }
    }

    //lop thao tac tren danh sach
    class DS_DTTM
    {
        List<DTTM> ls;
        public void NhapDS()
        {
            int n;
            Console.Write("Nhap so luong DTTM: ");
            while (int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 30)
                Console.Write("Nhap lai so luong DTTM: ");

            //khoi tao list
            ls = new List<DTTM>();
            //nhap vao danh sach
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap thong tin cho DTTM thu {0}: ",i + 1);
                DTTM dt = new DTTM();
                dt.Nhap();
                ls.Add(dt);
            }
        }

        //sap xep 
        public void SapXep()
        {
           for (int i = 0; i < ls.Count; i++)
            {
                for (int j = i + 1; j < ls.Count; j++)
                {
                    if (ls[i].Gianhap < ls[j].Gianhap)
                    {
                        DTTM dt = new DTTM();
                        dt = ls[i];
                        ls[i] = ls[j];
                        ls[j] = dt;
                    }
                }
            }
        }

        //XUAT DANH SACH
        public void XuatDS()
        {
            foreach (DTTM dt in ls)
            {
                dt.Xuat();
            }
        }
        public int Dem()
        {
            int x;
            Console.Write("Nhap nam san xuat can dem: ");
            while(!int.TryParse(Console.ReadLine(), out x))
            {
                Console.Write("Nhap lai nam san xuat: ");
            }
            //dem
            int c = 0;
            foreach (DTTM dt in ls)
            
                if (dt.Namsx == x)
                    c++;
            return c;
        }
    }
}
