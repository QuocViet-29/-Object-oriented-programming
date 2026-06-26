using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_TranQuocViet_65134313
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Lab4
    {
        internal class Shape
        {
            string name;
            //khoi tao
            public Shape(string n = "Triangle")
            {
                name = n;
            }
            //tinh chu vi: ảo
            public virtual float Cal_Pre()
            {
                return 0;
            }
            //tinh dien tich: ảo
            public virtual float Cal_Area()
            {
                return 0;
            }
            //xuat
            public void OutPut()
            {
                Console.WriteLine($"{name}\t{Cal_Pre()}\t{Cal_Area()}");
            }
        }
        //lop dan xuat
        class Triangle : Shape
        {
            float a, b, c;
            public Triangle(string n = "Triangle", float a = 2, float b = 3, float c = 4) : base(n)
            {
                this.a = a; this.b = b; this.c = c;
            }
            //tinh chu vi: ghi de override
            public override float Cal_Pre()
            {
                return a + b + c;
            }
            //tinh dien tich: ghi de override
            public override float Cal_Area()
            {
                float p = Cal_Pre() / 2;
                return (float)Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            }
        }
        //lop dan xuat
        class Rectangle : Shape
        {
            float d, r;
            public Rectangle(string n = "Rectangle", float d = 10, float r = 4) : base(n)
            {
                this.d = d; this.r = r;
            }
            //tinh chu vi: ghi de override
            public override float Cal_Pre()
            {
                return (d + r) * 2;
            }
            //tinh dien tich: ghi de override
            public override float Cal_Area()
            {
                return d * r;
            }
        }
        //lop danh sach n hinh
        class List_Shape
        {
            List<Shape> ls;
            //nhap danh sach hinh
            public void Create_List()
            {
                int n;
                Console.Write("Nhap so luong hinh:");
                while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 20)
                    Console.Write("Nhap lai so luong hinh:");
                //khoi tao
                ls = new List<Shape>(n);
                //nhap danh sach
                bool choice;//true: Rectangle
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("Hinh thu {0} la Rectangle (true|false):", i + 1);
                    while (!bool.TryParse(Console.ReadLine(), out choice))
                        Console.WriteLine("Hinh thu {0} la Rectangle (true|false):", i + 1);
                    Shape shape;//khai bao doi tuong nhap vao
                    if (choice) //nhap doi tuong Rectangle
                    {
                        float d, r;
                        Console.Write("Nhap chieu dai, chieu rong:");
                        while (!float.TryParse(Console.ReadLine(), out d) || d <= 0)
                            Console.Write("Nhap lai chieu dai:");
                        while (!float.TryParse(Console.ReadLine(), out r) || r <= 0)
                            Console.Write("Nhap lai chieu rong:");
                        shape = new Rectangle("Rectange", d, r);//doi tuong thuc su se la Rectangle
                    }
                    else //nhap doi tuong Triangle
                    {
                        float a, b, c;
                        do
                        {
                            Console.Write("Nhap 3 canh tam giac:");
                            while (!float.TryParse(Console.ReadLine(), out a) || a <= 0)
                                Console.Write("Nhap lai canh a:");
                            while (!float.TryParse(Console.ReadLine(), out b) || b <= 0)
                                Console.Write("Nhap lai canh b:");
                            while (!float.TryParse(Console.ReadLine(), out c) || c <= 0)
                                Console.Write("Nhap lai canh c:");
                        } while (a + b <= c || a + c <= b || b + c <= a);
                        shape = new Triangle("Triangle", a, b, c);
                    }
                    ls.Add(shape);//them vao list
                }
            }
            //xuat n hinh
            public void Out_List()
            {
                foreach (var shape in ls)
                    shape.OutPut();
            }
            //tinh trung binh dien tich cac Rectangle
            public float Avg_Rectangle()
            {
                float s = 0;//tong dien tich
                int c = 0; // dem so luong Rectangle
                for (int i = 0; i < ls.Count; i++)
                    if (ls[i].GetType() == typeof(Rectangle))
                    {
                        s += ls[i].Cal_Area();
                        c++;
                    }
                return s / c;
            }
        }
    }
}
