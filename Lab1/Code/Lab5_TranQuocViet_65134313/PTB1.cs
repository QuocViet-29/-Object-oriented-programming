using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_TranQuocViet_65134313
{
    internal class PTB1
    {
        protected float b, c;
        public PTB1()
        {

        }
        public PTB1(float b, float c)
        {
            this.b = b;
            this.c = c;
        }
        //giai
        public string Giai()
        {
            if (b == 0)
            {
                if (c == 0)
                    return "Phương trình vô số nghiệm";
                else
                    return "Phương trình vô nghiệm";
            }
            else
            {
                return "Phương trình có nghiệm x = " + (-c / b).ToString();
            }
        }
    }

    //phuong trinh bac 2
    class PTB2 : PTB1
    {
        float a;
        public PTB2() : base()
        {

        }
        public PTB2(float a, float b, float c) : base(b, c)
        {
            this.a = a;
        }
        public new string Giai()
        {
            if (a == 0)
            {
                return base.Giai();
            }
            else
            {
                float delta = b * b - 4 * a * c;
                if (delta < 0)
                    return "Phương trình vô nghiệm";
                else if (delta == 0)
                    return "Phương trình có nghiệm kép x1 = x2 = " + (-b / (2 * a)).ToString();
                else
                    return "Phương trình có 2 nghiệm phân biệt x1 = " + ((-b + Math.Sqrt(delta)) / (2 * a)).ToString() + " và x2 = " + ((-b - Math.Sqrt(delta)) / (2 * a)).ToString();
            }
        }
    }
}
