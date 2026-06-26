using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    internal class HocPhan
    {
        string maHP, tenHP;
        byte soTC;
        bool daicuong;//daicuong:true
                      //khoi tao
        public HocPhan(string ma = "SOT331", string ten = "OOP", byte so = 3, bool dc = false)
        {
            maHP = ma; tenHP = ten; soTC = so; daicuong = dc;
        }

        public byte SoTC { get => soTC; set => soTC = value; }

        //nhap thong tin hoc phan
        public void Nhap()
        {
            Console.Write("Nhap ma hoc phan:");
            maHP = Console.ReadLine();
            Console.Write("Nhap ten hoc phan:");
            tenHP = Console.ReadLine();
            Console.Write("Nhap so tin chi hoc phan:");
            while (!byte.TryParse(maHP, out soTC) || soTC < 0 || soTC > 10)
                Console.Write("Nhap lai so tin chi hoc phan:");
            Console.Write("Hoc phan la dai cuong (true|false):");
            while (!bool.TryParse(maHP, out daicuong))
                Console.Write("Hoc Phan la dai cuong(true|false):");
        }
        //tinh tien hoc phi
        public int TinhHP()
        {
            if (daicuong)
                return soTC * 310;
            else
                return soTC * 550;
        }
        //xuat thong tin
        public void Xuat()
        {
            Console.WriteLine($"{maHP}\t {tenHP}\t {soTC}\t {TinhHP()}");
        }
        //toan tu +
        public static int operator +(int t, HocPhan hp)
        {
            return t + hp.TinhHP();
        }
        //so sanh
        public static bool operator <(HocPhan hp1, HocPhan hp2)
        {
            return hp1.soTC < hp2.soTC;
        }
        public static bool operator >(HocPhan hp1, HocPhan hp2)
        {
            return hp1.soTC > hp2.soTC;
        }
    }
    class HDHocPhi
    {
        string maSV, hoten;
        int n;
        HocPhan[] ds;
        //khoi tao
        public HDHocPhi(string ma = "", string ten = "")
        {
            maSV = ma;
            hoten = ten;
            ds = new HocPhan[n];
        }
        public void Nhap()
        {
            Console.Write("Nhap ma sinh vien: ");
            maSV = Console.ReadLine();
            Console.Write("Nhap ho ten sinh vien: ");
            hoten = Console.ReadLine();
            Console.Write("Nhap so luong hoc phan: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 9)
                Console.Write("Nhap lai so luong hoc phan: ");
            ds = new HocPhan[n];
            //nhap n hoc phan
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap thong tin hoc phan thu {0}", i + 1);
                ds[i] = new HocPhan();
                ds[i].Nhap();
            }
        }
        // tinh tong so tin chi
        public int TinhTongTC()
        {
            int s = 0;
            foreach (HocPhan hp in ds)
            {
                s = s + hp.SoTC;
            }
            return s;
        }
        //sap xep
        void SapXep()
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[i] < ds[i])//ds[i].soTC<ds[j].soTC
                    {
                        HocPhan hp = new HocPhan();
                        hp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = hp;
                    }
                }
            }
        }
        //xuat 
        public void Xuat()
        {
            Console.WriteLine($"{maSV}\t{hoten}");
            Console.WriteLine("Danh sach cac hoc phan");
            //sap xep
            SapXep();
            foreach (HocPhan hp in ds)
                hp.Xuat();
            //tinh tong hoc phi
            int s = 0;
            foreach (HocPhan hp in ds)
                s += s + hp; //toan tu +
            Console.WriteLine("Tong hoc phi {0}", s);
        }
    }

}