using Lab4_TranQuocViet_65134313.Lab4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_TranQuocViet_65134313
{
    class Program
    {
        //bai4.1
        static void Bai4_1()
        {
            PTB1 pt = new PTB1();
            pt.Nhap();
            pt.Xuat();
            pt.Giai();

            PTB2 pt2 = new PTB2();
            pt2.Nhap();
            pt2.Xuat();
            pt2.Giai();
        }
        
        static void Bai4_2()
        {
            DS_DTTM ds = new DS_DTTM();
            ds.NhapDS();
            ds.SapXep();
            ds.XuatDS();
            Console.WriteLine($"So luong: {ds.Dem()}");
        }
        //bai 4.3
        static void Bai4_3()
        {
            List_Shape ls = new List_Shape();
            ls.Create_List();
            ls.Out_List();
            Console.WriteLine($"Dien tich TB cac Rectangle {ls.Avg_Rectangle()}");
        }
        static void Main(string[] args)
        {
            //Bai4_1();
            Bai4_2();
            Console.ReadKey();
        }
    }
}
