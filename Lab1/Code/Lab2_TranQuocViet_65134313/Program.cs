using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    class Program
    {
        //Bai2_1
        static void Bai2_1()
        {
            //tao doi tuong dung khoi tao khong tham so
            Time t1 = new Time();
            //tao doi tuong dung khoi tao co tham so
            Console.Write("Nhap gio, phut, giay: ");
            int h=int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            int s = int.Parse(Console.ReadLine());
            Time t2 = new Time(h,m,s);
            Console.WriteLine("Thong tin cua 2 doi tuong: ");
            t1.Show();
            t2.Show();
            //thiet lap gia tri moi cho t1.hour=h
            t1.Set_Hour(h);
                        //t1.Second = s;
            //tong so giay
            int sogiay = (t2.Get_Hour() - t1.Get_Hour())*3600 + (t2.Minute-t1.Minute)*60+(t2.Second-t1.Second);
            Console.WriteLine("Tong so giay giua t2 - t1: {0}",sogiay);
        }
        //Bai2_2
        static void Bai2_2()
        {
            HCN h1=new HCN(); //khoi tao khong tham so
            Console.WriteLine("Nhap chieu dai, chieu rong: ");
            float d=float.Parse(Console.ReadLine());
            float r=float.Parse(Console.ReadLine());
            HCN h2 = new HCN(d,r); //khoi tao co tham so
            HCN h3 = new HCN(h2); //khoi tao sao chep

            Console.WriteLine("Thong tin 3 doi tuong HCN: ");
            h1.Xuat();
            h2.Xuat();
            h3.Xuat();
            //cap nhat h1
            Console.WriteLine("Cap nhat gia tri cho doi tuong h1: ");
            h1.Capnhat();
            //tinh tong dien tich
            float dt=h1.DienTich() + h2.DienTich() + h3.DienTich();
            Console.WriteLine("Tong dien tich 3 HCN: {0}", dt);
        }
        //Bai2_3
        static void Bai2_3() { 
            Chuoi s=new Chuoi();
            s.Chuyendong();
        }
        //Bai2_4
        static void Bai2_4() { 
            Phanso p1=new Phanso(3,4);
            Phanso p2 = new Phanso(5, 6);
            Phanso p3=new Phanso();
            p1.Hienthi();
            p2.Hienthi();
            //p3 = p1.Cong(p1, p2);
            //p3 = p1.Cong1(p2);
            //p3 = p1 + p2;
            // phuong thuc
            Console.WriteLine("Cong 2 phan so dung phuong thuc: ");
            p3 = p1.Cong(p1, p2); //p3=p1.Cong1(p2);
            p3=p3.Rutgon();
            p3.Hienthi();
            //toan tu + 
            Console.WriteLine("Cong 2 phan so dung toan tu: ");
            p3 = p1 + p2;
            p3=p3.RutGon1();
            p3.Hienthi();
            //so sanh
            if (p1 > p2)
                Console.WriteLine("p1>p2");
            else if (p1 == p2)
                Console.WriteLine("p1==p2");
            else Console.WriteLine("p1<p2");
        
        }
        //bai2_5
        static void Bai2_5()
        {
            Point p1 = new Point();//khoi tao khong tham so
            Point p2 = new Point(3, 4);//khoi tao co tham so
            p1.Xuat();
            p2.Xuat();
            Console.Write("Cap nhat toa do diem p1:");
            p1.CapNhat();
            double kc = p1.Khoangcach(p2);
            Console.WriteLine($"Khoang cach giua 2 diem: {kc}");

        }
        //bai2_6
        static void Bai2_6()
        {
            veMayBay ve1 = new veMayBay();
            veMayBay ve2 = new veMayBay("VN123", "Nha Trang - Ha Noi", DateTime.Now.AddDays(5), 2100, true);
            //xuat ra thong tin 2 doi tuong vua nhap
            Console.Write("Thong tin ve 1:");
            ve1.Xuatthongtin();
            Console.Write("Thong tin ve 2:");
            ve2.Xuatthongtin();
            //nhap thong tin cho doi tuong ve1
            Console.Write("Nhap lai thong tin ve 1:");
            Console.WriteLine("\b");
            ve1.Nhap();
            //xuat ra thong tin doi tuong co gia ve cao nhat
            double giave1 = ve1.TinhTien();
            double giave2 = ve2.TinhTien();
            Console.WriteLine("Ve co gia cao nhat:");
            if (giave1 > giave2)
            {
                ve1.Xuatthongtin();
            }
            else
            {
                ve2.Xuatthongtin();
            }

        }
        //bai2_7
        static void Bai2_7()
        {
            //thiet lap ma hoa va mau sac 
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;
            Console.BackgroundColor = ConsoleColor.DarkBlue; // Màu nền
            Console.ForegroundColor = ConsoleColor.White; // Màu chữ
            Console.Clear(); // Xóa màn hình
            //nhap thong tin
            Console.Write("Nhap ho va ten:");
            string hoTen = Console.ReadLine();
            Console.Write("Nhap can nang (kg):");
            double canNang = double.Parse(Console.ReadLine());
            Console.Write("Nhap chieu cao (m):");
            double chieuCao = double.Parse(Console.ReadLine());
            //tao doi tuong
            Adult a = new Adult(hoTen, canNang, chieuCao);//khoi tao co tham so
            //xuat thong tin
            Console.WriteLine("\nThong tin nguoi vua nhap:");
            a.Xuat();
        }
        static void Main(string[] args)
        {
            //Bai2_1();
            //Bai2_2();
            //Bai2_3();
            //Bai2_4();
            //Bai2_5();
            //Bai2_6();
            Bai2_7();

            Console.ReadKey();

        }
    }
}
