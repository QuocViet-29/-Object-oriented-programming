using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_T5
{
    internal class PTB1
    {
        protected float b, c;
        //khoi tao
        public PTB1() { }
        public PTB1(float b, float c)
        {
            this.b = b; this.c = c;
        }
        //Giai
        public string Giai()
        {
            if (b == 0)
                if (c == 0)
                    return "PT VSN!";
                else
                    return "PT VN!";
            else
                return "PT co nghiem x = " + (-c / b).ToString();
        }
    }
    //phương trinh bac 2
    class PTB2 : PTB1
    {
        float a;
        public PTB2() : base() { }
        public PTB2(float a, float b, float c) : base(b, c)
        {
            this.a = a;
        }
        //Giai
        public new string Giai()
        {
            if (a == 0)
                return base.Giai();
            else
            {
                float del = b * b - (4 * a * c);
                if (del < 0)
                    return "PT VN!";
                else if (del == 0)
                {
                    float x = -b / (2 * a);
                    return "PT co nghiem kep x1 = x2 = " + x.ToString();
                }
                else
                {
                    float x1 = (-b - (float)Math.Sqrt(del)) / (2 * a);
                    float x2 = (-b - (float)Math.Sqrt(del)) / (2 * a);
                    return "PT co 2 nghiem x1 = " + x1.ToString() + ", x2 = " + x2.ToString();
                }
            }
        }
    }
}
