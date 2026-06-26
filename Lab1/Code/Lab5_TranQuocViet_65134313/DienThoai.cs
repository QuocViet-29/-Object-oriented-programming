using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_TranQuocViet_65134313
{
    internal class DienThoai
    {
        public String maSo { get; set; }
        public String nhanHieu { get; set; }
        public float giaNhap { get; set; }
        public String hinhAnh { get; set; }

        //khoi tao
        public DienThoai()
        {
           
        }
        public DienThoai(String ma, String hieu, float gia, String hinh)
        {
            maSo = ma;
            nhanHieu = hieu;
            giaNhap = gia;
            hinhAnh = hinh;
        }
        //tinh gia ban
        public float TinhGB()
        {
            if (nhanHieu.CompareTo("iphone") == 0)
                return 1.5f * giaNhap;
            else
                return 1.3f*giaNhap;
        }
        //phuong thuc so sanh Icompareable
        public int CompareTo(DienThoai other)
        {
            if (giaNhap< other.giaNhap)
                return 1;
            else if (giaNhap == other.giaNhap)
                return 0;
            else
                return -1;

        }

    }
}
