using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    class Phanso
    {
        int tuso, mauso;
        //khoi tao khong tham so
        public Phanso()
        {
            tuso = 0;
            mauso = 1;
        }
        public Phanso (int ts, int ms)
        {
            tuso = ts;
            mauso = ms;
        }
        public Phanso(Phanso ps)
        {
            tuso = ps.tuso;
            mauso = ps.mauso;
        }
        //phuong thuc cong
        public Phanso Cong(Phanso p1,  Phanso p2)
        {
            Phanso kq=new Phanso();
            kq.tuso = p1.tuso*p2.mauso+p2.tuso*p1.mauso;
            kq.mauso = p1.mauso * p2.mauso;
            return kq;
        }
        public Phanso Cong1(Phanso p2)
        {
            Phanso kq=new Phanso();
            kq.tuso=tuso*p2.mauso+p2.tuso*mauso;
            kq.mauso=mauso*p2.mauso;
            return kq;
        }
        //toan tu + 
        public static Phanso operator +(Phanso ps1, Phanso ps2)
        {
            Phanso kq = new Phanso();
            kq.tuso = ps1.tuso * ps2.mauso + ps2.tuso * ps1.mauso;
            kq.mauso = ps1.mauso * ps2.mauso;
            return kq;
        }
        //toan tu so sanh
        public static bool operator<(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso < p2.tuso * p1.mauso);
        }
        public static bool operator >(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso > p2.tuso * p1.mauso);
        }
        public static bool operator ==(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso == p2.tuso * p1.mauso);
        }
        public static bool operator !=(Phanso p1, Phanso p2)
        {
            return (p1.tuso * p2.mauso != p2.tuso * p1.mauso);
        }
        //tim uoc chung lon nhat
        int UCLN (int x, int y)
        {
            while (x!=y){
                if (x > y) x -= y;
                else if (x<y) y -= x;
            }
            return x;
        }
        //phuong thuc rut gon phan so
        public Phanso Rutgon()
        {
            //Cach1
            //Phanso kq=new Phanso();
            //int t = UCLN(tuso, mauso);
            //kq.tuso = tuso / t;
            //kq.mauso = -mauso / y;
            //return kq;
            //Cach 2
            int t=UCLN (tuso, mauso);
            return new Phanso(tuso / t, mauso / t);
        }
        public void Hienthi()
        {
            Console.WriteLine($"{tuso}/{mauso}");
        }
        public Phanso RutGon1()
        {
            int t=UCLN(tuso, mauso);    
            tuso = tuso/t;
            mauso = mauso/t;
            return this;
        }
    }
}
