using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiThuCk
{
    internal class Program
    {
        static void Bai6_1()
        {
            DS_XeMay ds = new DS_XeMay();
            ds.nhap();
            ds.Xuat();
            Console.WriteLine("So luong xe het bao hanh: {0}", ds.DemXe());
        }
        static void Bai6_2()
        {
            DS_VeBus ds = new DS_VeBus();
            ds.Nhap();
            ds.Xuat();
            Console.WriteLine("So luong: {0}", ds.DemVe());
            ds.XoaVe();
            Console.WriteLine("Danh sach ve sau khi xoa:");
            ds.Xuat();
            ds.Them();
        }

        static void Main(string[] args)
        {
            //Bai6_1();
            Bai6_2();
        }
    }
}
