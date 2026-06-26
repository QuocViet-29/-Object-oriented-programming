using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV
{
    internal class KQHP
    {
        string maHP, tenHP;
        float DTB;
        byte soTC;

        public float DTB1 { get => DTB; set => DTB = value; }
        public byte SoTC { get => soTC; set => soTC = value; }

        //Nhap
        public void Nhap()
        {
            Console.Write("Nhap ma HP: ");
            maHP = Console.ReadLine();
            Console.Write("Nhap ten HP: ");
            tenHP = Console.ReadLine();
            Console.Write("Nhap diem trung binh: ");
            DTB = float.Parse(Console.ReadLine());
            Console.Write("Nhap so tin chi: ");
            soTC = byte.Parse(Console.ReadLine());
        }
    }
    class Sinhvien
    {
        string mssv, hoTen;
        bool gtinh;
        static byte tongTC = 144;
        //thuoc tinh chi moi lien ket
        KQHP[] dshp;
        //phuong thuc
        public void Nhap()
        {
            Console.Write("Nhap MSSV: ");
            mssv = Console.ReadLine();
            Console.Write("Nhap ho ten: ");
            hoTen = Console.ReadLine();
            Console.Write("Nhap gioi tinh (true: nam, false: nu): ");
            gtinh = bool.Parse(Console.ReadLine());
            //nhap danh sach KQHP
            Console.Write("Nhap so luong HP: ");
            int n = int.Parse(Console.ReadLine());
            dshp = new KQHP[n]; //khoi tao ds
            for (int i = 0; i < n; i++)
            {
                dshp[i] = new KQHP();
                dshp[i].Nhap();
            }
        }
        //Tinh diem trung binh
        public float TinhTBC ()
        {
            float s = 0;
            int t = 0;
           foreach (KQHP hp in dshp)
           {
                s = s + hp.DTB1* hp.SoTC;
                t = t + hp.SoTC;
            }
            return s / t;
        }
        public float TinhTBTL()
        {
            float s = 0;
            int t = 0;
            foreach (KQHP hp in dshp)
            {
                if (hp.DTB1 >= 5)
                {
                    s = s + hp.DTB1 * hp.SoTC;
                    t = t + hp.SoTC;
                }
            }
            return s / t;
        }
        public bool XetTN()
        {
            int t = 0;
            foreach (KQHP hp in dshp)
            {
                if (hp.DTB1 >= 5)
                    t = t + hp.SoTC;
            }
            if (t>=tongTC)
                return true;
            return false;
        }
    }
}
