using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    class Circle
    {
        float r;
        //khoi tao
        public Circle()
        {
            r = 1;
        }
        public Circle(float r)
        {
            this.r = r;
        }
        //tính chu vi, dien tich
        public double Cal_Perimeter()
        {
            return 2 * Math.PI * r;
        }
        public double Cal_Area()
        {
            return Math.PI * r * r;
        }
        //hien thi thong tin
        public void Info()
        {
            Console.WriteLine($"ban kinh {r}, chu vi {Cal_Perimeter()}, dien tich {Cal_Area()}");
        }
        //toan tu cong
        public static double operator+(double d,Circle c)
        {
            return d + c.Cal_Area();
        }
        //toan tu so sanh <
        public static bool operator<(Circle c1, Circle c2)
        {
            return c1.Cal_Perimeter() < c2.Cal_Perimeter();
        }
        public static bool operator >(Circle c1, Circle c2)
        {
            return c1.Cal_Perimeter() > c2.Cal_Perimeter();
        }
    }
    //danh sach n Circle
    class List_Circle
    {
        int n;
        Circle[] ds;
        //nhap n Circle
        public void Input_List()
        {
            Console.Write("Nhap so luong duong tron:");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 2 || n >= 30)
                Console.Write("Nhap lai so luong duong tron:");
            Circle[] ds = new Circle[n];
            for (int i = 0; i < n; i++)
            {
                float r;
                Console.Write("Nhap ban kinh duong tron thu {0}:",i+1);
                while (!float.TryParse(Console.ReadLine(), out r) || r <= 0)
                    Console.Write("Nhap lai ban kinh duong tron:");
                ds[i] = new Circle(r);
            }
        }
        //xuat n Circle
        public void OutPut_List()
        {
            foreach (Circle c in ds)
                c.Info();
        }
        //tinh tong dien tich n Circle
        public double Sum_Area()
        {
            double s = 0;
            foreach (Circle c in ds)
                s = s + c; // c.Cal_Area();
            return s;
        }
        //tim duong tron co chu vi lon nhat
        public Circle Find_Max()
        {
            Circle max = new Circle();
            max = ds[0];//gia su phan tu dau tien la lon nhat
            for (int i = 1; i < ds.Length; i++)
                if (max < ds[i]) //max.Cal_Perimeter() < ds[i].Cal_Perimeter()
                    max = ds[i];
            return max;
        }
    }

}
