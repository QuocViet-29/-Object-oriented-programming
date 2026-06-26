using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TuanHocSo
{
    internal class Program
    {
        private static string loaiCanBo;
        static void Main(string[] args)
        {
            int n;
            do
            {
                Console.Write("Nhap so luong can bo nhan vien (5<=n<=30): ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 5 || n > 30);
            CanBo[] danhSachCanBo = new CanBo[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap thong tin cho can bo thu {i + 1}:");
                do
                {
                    Console.Write("Loai can bo (TRUE - Nhan vien hanh chinh, FALSE - Giao vien): ");
                    loaiCanBo = Console.ReadLine();
                    if (loaiCanBo != "TRUE" && loaiCanBo != "FALSE")
                    {
                        Console.WriteLine("Loai can bo khong hop le. Vui long nhap lai.");
                    }
                } while (loaiCanBo != "TRUE" && loaiCanBo != "FALSE");

                if (loaiCanBo == "TRUE")
                {
                    NhanVienHanhChinh nvhc = new NhanVienHanhChinh();
                    nvhc.NhapThongTin();
                    danhSachCanBo[i] = nvhc;
                }
                else if (loaiCanBo == "FALSE")
                {
                    GiaoVien gv = new GiaoVien();
                    gv.NhapThongTin();
                    danhSachCanBo[i] = gv;
                }
            }

            Console.WriteLine("\nBang luong can bo nhan vien:");
            foreach (var cb in danhSachCanBo)
            {
                cb.InThongTin();
                Console.WriteLine();
            }
        }
    }
}
