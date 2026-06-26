using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topic5
{
    //lop co so = lop cha
    internal class Canbo
    {
        protected string maso, hoten;
        protected bool gioitinh;
        //khoi tao
        public Canbo() 
        {
            maso = ""; hoten = ""; gioitinh = true;
        }
        public Canbo(string m, string ht, bool gt)
        {
            maso = m; hoten = ht; gioitinh = true;
        }
        public Canbo(Canbo cb) 
        {
            maso = cb.maso;
            hoten = cb.hoten;
            gioitinh= cb.gioitinh;

        }
        //tinh luong
        public float TinhLuong()
        {
            return 0;
        }
        public void Nhap()
        {
            Console.WriteLine("Nhap ma so:");
            maso=Console.ReadLine();
            Console.WriteLine("Nhap ho ten:");
            hoten=Console.ReadLine();
            Console.WriteLine("Nhap gioi tinh:");
            gioitinh= bool.Parse(Console.ReadLine());
        }
        //in bang luong
        public void InBL()
        {
            Console.WriteLine($"{maso}\t {hoten}\t {TinhLuong()}");

        }
    }
    //lop dan xuat = lop con
    class NVHC : Canbo
    {
        byte songaycong;
        float luongthang;
        //khoi tao
        public NVHC() : base()
        {

            songaycong = 0; luongthang = 0;
        }
        public NVHC(string m, string ht, bool gt, byte cong, float luong):base(m, ht, gt)
        {
            songaycong = cong;
            luongthang = luong;
        }
        public NVHC( NVHC nv) : base( (Canbo)nv)
        {
            songaycong=nv.songaycong;
            luongthang=nv.luongthang;
        }

        //tinh luong: co che dinh nghia lai phuong thuc o lop co so
        public new float TinhLuong()
        {
            return songaycong * luongthang / 26;
        }
        //nhap
        public void Nhap()
        {
            base.Nhap();
            Console.WriteLine("So ngay cong:");
            songaycong = byte.Parse(Console.ReadLine());
            Console.WriteLine("Nhap luong thang:");
            luongthang= float.Parse(Console.ReadLine());
        }
        //in bang luong
        public new void InBL()
        {
            Console.WriteLine($"{maso}\t {hoten}\t {TinhLuong()}");

        }
    }
    class GV: Canbo
    {
        byte sotiet;
        float thulao;
        //khoi tao
        public GV() : base()
        {

            sotiet = 0; thulao = 0;
        }
        public GV(string m, string ht, bool gt, byte cong, float luong) : base(m, ht, gt)
        {
            sotiet = cong;
            thulao = luong;
        }
        public GV(GV nv) : base((Canbo)nv)
        {
            sotiet = nv.sotiet;
            thulao = nv.thulao;
        }

        //tinh luong: co che dinh nghia lai phuong thuc o lop co so
        public new float TinhLuong()
        {
            return sotiet * thulao ;
        }
        //nhap
        public void Nhap()
        {
            base.Nhap();
            Console.WriteLine("Nhap so tiet:");
            sotiet = byte.Parse(Console.ReadLine());
            Console.WriteLine("Nhap thu lao:");
            thulao = float.Parse(Console.ReadLine());
        }
        //in bang luong
        public new void InBL()
        {
            Console.WriteLine($"{maso}\t {hoten}\t {TinhLuong()}");

        }
    }

}
