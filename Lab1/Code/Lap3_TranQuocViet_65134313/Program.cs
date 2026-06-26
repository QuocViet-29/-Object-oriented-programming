using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3_TranQuocViet_65134313
{
    class Program
    {
        static void Bai3_2()
        {
            //Cach1
                //nhap n Circle
                int n;
                Console.Write("Nhap so luong duong tron:");
                while (!int.TryParse(Console.ReadLine(), out n) || n <= 2 || n >= 30)
                    Console.Write("Nhap lai so luong duong tron:");
                Circle[] ds = new Circle[n];
                for (int i = 0; i < n; i++)
                {
                    float r;
                    Console.Write("Nhap ban kinh duong tron:");
                    while (!float.TryParse(Console.ReadLine(), out r) || r <= 0)
                        Console.Write("Nhap lai ban kinh duong tron:");
                    ds[i] = new Circle(r);
                }

                //in thong tin n Cicle
                foreach (Circle c in ds)
                    c.Info();

                //tinh tong dien tich n Cicle
                double s = 0;
                foreach (Circle c in ds)
                    s = s + c; // c.Cal_Area();
                Console.WriteLine("Tong dien tich n Circle la {0}", s);

                //tìm đường tròn có chu vi lớn nhất
                Circle max = new Circle();
                max = ds[0];//gia su phan tu dau tien la lon nhat
                for (int i = 1; i < ds.Length; i++)
                    if (max < ds[i]) //max.Cal_Perimeter() < ds[i].Cal_Perimeter()
                        max = ds[i];
                Console.WriteLine("Duong tron co chu vi lon nhat:");
                max.Info();
        }
        static void Bai3_3()
        {
            HDHocPhi hD = new HDHocPhi();
            hD.Nhap();
            hD.Xuat();
            Console.WriteLine("Tong so tin chi {0}", hD.TinhTongTC());
        }
        // Bai 3.4
        static void Bai3_4()
        {
            Console.Write("Nhap so luong phieu luu tru (1 < n < 30): ");
            int n = int.Parse(Console.ReadLine());

            List<PhieuLuuTru> danhSachPhieu = new List<PhieuLuuTru>();

            // Nhập thông tin cho n phiếu lưu trú
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap thong tin phieu luu tru {i + 1}:");
                PhieuLuuTru phieu = new PhieuLuuTru();
                phieu.Nhap();
                danhSachPhieu.Add(phieu);
            }

            // Xuất danh sách phiếu lưu trú theo thứ tự giảm dần số ngày ở
            Console.WriteLine("\nDanh sach phieu luu tru theo thu tu giam dan so ngay o:");
            danhSachPhieu = danhSachPhieu.OrderByDescending(p => p.SoNgayO()).ToList();
            danhSachPhieu.ForEach(p => p.Xuat());

            // Đếm số lượng phiếu thuộc quý 4 năm 2024
            int soLuongQuy4 = danhSachPhieu.Count(p => p.ThuocQuy4Nam2024());
            Console.WriteLine($"\n Dem so luong phieu luu tru quy 4 nam 2024: {soLuongQuy4}");

            // Tính tổng tiền phòng và tiền phòng trung bình
            double tongTienPhong = danhSachPhieu.Aggregate(0.0, (tong, p) => tong + p);
            double tienPhongTB = tongTienPhong / n;
            Console.WriteLine($"\nTien phong tb: {tienPhongTB}");
        }

        // Bai 3.5
        static void Bai3_5()
        {
            Console.Write("Nhap so luong thanh nien (2 < n < 100): ");
            int n;
            do
            {
                n = int.Parse(Console.ReadLine());
            } while (n <= 2 || n >= 100);

            List<Adult> danhSach = new List<Adult>();

            // Nhập danh sách thanh niên
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap thong tin thanh nien thu {i + 1}:");
                Adult tn = new Adult();
                tn.Nhap();
                danhSach.Add(tn);
            }

            // Lọc danh sách thanh niên đủ điều kiện
            List<Adult> duDieuKien = danhSach.Where(tn => tn.DuDieuKien()).ToList();

            // Xuất danh sách đủ điều kiện
            Console.WriteLine("\nDanh sach thanh nien du dieu kien tham gia nghia vu quan su:");
            if (duDieuKien.Count > 0)
            {
                duDieuKien.ForEach(tn => tn.Xuat());
            }
            else
            {
                Console.WriteLine("Khong co thanh nien nao du dieu kien.");
            }
        }
        // Bai 3.6
        static void Bai3_6()
        {
            Console.Write("NNhap so luong học vien: ");
            int n = int.Parse(Console.ReadLine());

            List<HocVien> danhSach = new List<HocVien>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap thong tin hoc vien {i + 1}:");
                HocVien hv = new HocVien();
                hv.Nhap();
                danhSach.Add(hv);
            }

            // Sắp xếp danh sách học viên theo số tiết học tăng dần
            danhSach.Sort((a, b) => a.SoTiet.CompareTo(b.SoTiet));

            Console.WriteLine("\nDanh sach hoc vien:");
            danhSach.ForEach(hv => hv.Xuat());

            // Tính tổng tiền học phí
            int tongHocPhi = danhSach.Aggregate(0, (sum, hv) => sum + hv);
            Console.WriteLine($"Tong hoc phi cua {n} hoc vien: {tongHocPhi} VND");
        }
        static void Main(string[] args)
        {
            Bai3_6();
        }
    }
}
