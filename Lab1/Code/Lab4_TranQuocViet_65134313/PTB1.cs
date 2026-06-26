using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_TranQuocViet_65134313
{
    internal class PTB1
    {
        //khoi tao
       protected float b;
       protected float c;
        public PTB1()
        {
            b = 0; c= 0;
        }
        public PTB1(float b, float c)
        {
            this.b = b;
            this.c = c;
        }
        //nhap
        public void Nhap()
        {
            Console.Write("Nhap he so b,c: ");
            while(!float.TryParse(Console.ReadLine(), out b))
            {
                Console.Write("Nhap lai b: ");
            }
            while (!float.TryParse(Console.ReadLine(), out c))
            {
                Console.Write("Nhap lai c: ");
            }
        }
        //xuat
        public void Xuat()
        {
            Console.WriteLine("Phuong trinh bac nhat co dang: {0}x + {1} = 0", b, c);
        }
        //giai
        public void Giai()
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    Console.WriteLine("Phuong trinh co vo so nghiem");
                }
                else
                {
                    Console.WriteLine("Phuong trinh vo nghiem");
                }
            }
            else
            {
                Console.WriteLine("Phuong trinh co 1 nghiem x = {0}", -c / b);
            }
        }
    }
    class PTB2 : PTB1
    {
        float a;
        public PTB2():base()
        {
            a = 0;
        }
        public PTB2(float a, float b, float c) : base(b, c)
        {
            this.a = a;
        }
        //Nhap
        public void Nhap()
        {
            Console.Write("Nhap he so a: ");
            while (!float.TryParse(Console.ReadLine(), out a))
            {
                Console.Write("Nhap lai a: ");
            }
            base.Nhap();
        }
        //Xuat
        public new void Xuat()
        {
            Console.WriteLine("Phuong trinh bac 2 co dang: {0}x^2 + {1}x + {2} = 0", a, b, c);
        }
        //Giai
        public new void Giai()
        {
            if (a==0) //bx+c=0
            {
                base.Giai();
            }
            else
            {
                float delta = b * b - 4 * a * c;
                if (delta > 0)
                {
                    Console.WriteLine("Phuong trinh co 2 nghiem phan biet: x1 = {0}, x2 = {1}", (-b + Math.Sqrt(delta)) / (2 * a), (-b - Math.Sqrt(delta)) / (2 * a));
                }
                else if (delta == 0)
                {
                    Console.WriteLine("Phuong trinh co 1 nghiem kep: x = {0}", -b / (2 * a));
                }
                else
                {
                    Console.WriteLine("Phuong trinh vo nghiem");
                }
            }
        }
    }
}
