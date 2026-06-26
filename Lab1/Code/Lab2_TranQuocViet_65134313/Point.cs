using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    internal class Point
    {
        double x, y;
        public Point()//
        {
            x = 0;
            y = 0;
        }
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public void Xuat()
        {
            Console.WriteLine($"Toa do diemm: ({x}, {y})");
        }
        public void CapNhat()
        {
            Console.Write("Nhap x:");
            while (!double.TryParse(Console.ReadLine(), out x))
                Console.Write("Nhap x:");
            Console.Write("Nhap y:");
            while (!double.TryParse(Console.ReadLine(), out y))
                Console.Write("Nhap y:");
        }
        public double Khoangcach(Point p)
        {
            return Math.Sqrt(Math.Pow(x - p.x, 2) + Math.Pow(y - p.y, 2));
        }
    }
}
