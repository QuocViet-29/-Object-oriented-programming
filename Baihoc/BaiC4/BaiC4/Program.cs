using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiC4
{
    /*public class student
    {
        string _id, _name;
        public float _mark;

        public void Set(string i, string n, float m)
        {
            _id = i;
            _name = n;
            _mark = m;
        }
        public void Info()
        {
            Console.Write($"{_id}\t{_name}\t{_mark}");
        }
        public bool Schoolarship(float f)
        {
            if (_mark >= f) return true;
            else return false;
        }
    }*/
    internal class pheptoan
    {
        //khai bao thuoc tinh - field, attribute, data
        float a, b;
        private char c;
        //phuong thuc - method
        public void Nhap()
        {
            Console.Write("Nhap so nguyen thu 1: ");
            while (!float.TryParse(Console.ReadLine(), out a))
                Console.Write("Nhap lai so nguyen thu 1: ");
            Console.Write("Nhap so nguyen thu 2: ");
            while (!float.TryParse(Console.ReadLine(), out b))
                Console.Write("Nhap lai so nguyen thu 2: ");
            Console.Write("Nhap ki hieu phep toan (+,-,*,/): ");
            while (!char.TryParse(Console.ReadLine(), out c) || (c != '+' && c != '-' && c != '*' && c != '/'))
                Console.Write("Nhap lai ki hieu phep toan (+,-,*,/): ");
        }
        public float? Tinh()
        {
            float? kq = null;
            switch (c)
            {
                case '+': kq = a + b; break;
                case '-': kq = a - b; break;
                case '*': kq = a * b; break;
                case '/': if (b != 0)
                        kq = (float) a / b;
                    else Console.Write("loi chia 0!");
                    break;
            }
            return kq;
        }
        //in ket qua
        public void InKQ()
        {
            Console.WriteLine($"{a} {c} {b}  = {Tinh()}");
        }
}
    class Program
    {
        static void Main(string[] args)
        {
            //tao doi tuong
            pheptoan pt = new pheptoan();
            pt.Nhap();
            pt.InKQ();
            Console.ReadKey();
        }
    }
}
