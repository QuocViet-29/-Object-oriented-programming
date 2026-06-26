using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topic5
{
    class Program
    {
        static void Main(string[] args)
        {
            //NHAP 1 doi tuong nahn vien hoac GV
            Console.WriteLine("Nhap doi tuong NVHC (TRUE/FALSE):");
            bool loai= bool.Parse(Console.ReadLine());
            if (loai)
            {NVHC nv = new NVHC();
            nv.Nhap();
            nv.InBL();
            }
            else
            {
                GV gV = new GV();
                gV.Nhap();
                gV.InBL();
            }

            
        }
    }
}
