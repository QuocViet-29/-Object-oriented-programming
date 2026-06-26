using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_T5
{
    internal class DienThoai:IComparable<DienThoai>
    {
        public string maSo { get; set; }
        public string nhanHieu { get; set; }
        public float giaNhap { get; set; }
        public string hinhAnh { get; set; }
        //khoi tao
        public DienThoai(string text, string text1) { }
        public DienThoai(string ma, string hieu, float gia, string anh)
        {
            maSo = ma; nhanHieu = hieu; giaNhap = gia; hinhAnh = anh;
        }
        //tính giá bán
        public float TinhGB()
        {
            if (nhanHieu.CompareTo("Iphone") == 0)
                return giaNhap * 1.5f;
            else
                return giaNhap * 1.3f;
        }
        //điều kiện so sánh trong Sort() của list
        public int CompareTo(DienThoai other)
        {
            if (giaNhap < other.giaNhap) return 1;
            else if (giaNhap == other.giaNhap) return 0;
            else return -1;
        }
    }
}
