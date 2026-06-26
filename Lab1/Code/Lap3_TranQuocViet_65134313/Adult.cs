using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    public class Adult
    {
        private string hoTen;
        private int tuoi;
        private string sucKhoe; // "Tot", "Trung Binh", "Yeu"

        // Phương thức khởi tạo không tham số
        public Adult()
        {
            hoTen = "";
            tuoi = 18; // Mặc định là 18 tuổi
            sucKhoe = "Trung Binh";
        }

        // Phương thức khởi tạo có tham số
        public Adult(string hoTen, int tuoi, string sucKhoe)
        {
            this.hoTen = hoTen;
            this.tuoi = tuoi;
            this.sucKhoe = sucKhoe;
        }

        // Nhập thông tin thanh niên
        public void Nhap()
        {
            Console.Write("Nhap ho ten: ");
            hoTen = Console.ReadLine();

            Console.Write("Nhap tuoi: ");
            tuoi = int.Parse(Console.ReadLine());

            do
            {
                Console.Write("Nhap tinh trang suc khoe (Tot, Trung Binh, Yeu): ");
                sucKhoe = Console.ReadLine().Trim();
            } while (sucKhoe != "Tot" && sucKhoe != "Trung Binh" && sucKhoe != "Yeu");
        }

        // Kiểm tra thanh niên có đủ điều kiện nghĩa vụ không
        public bool DuDieuKien()
        {
            return sucKhoe == "Tot";
        }

        // Hiển thị thông tin
        public void Xuat()
        {
            Console.WriteLine($"Ho ten: {hoTen}, Tuoi: {tuoi}, Suc khoe: {sucKhoe}");
        }
    }
}
