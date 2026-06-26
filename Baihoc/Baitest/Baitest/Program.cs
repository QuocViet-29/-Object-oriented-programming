using System;
using System.Collections.Generic;

abstract class XeMay
{
    public string BienSo { get; set; }
    public int NamDangKy { get; set; }

    public XeMay() { }

    public XeMay(string bienSo, int namDangKy)
    {
        BienSo = bienSo;
        NamDangKy = namDangKy;
    }

    public virtual void NhapThongTin()
    {
        Console.Write("Nhập biển số: ");
        BienSo = Console.ReadLine();
        Console.Write("Nhập năm đăng ký: ");
        NamDangKy = int.Parse(Console.ReadLine());
    }

    public virtual void XuatThongTin()
    {
        Console.WriteLine($"Biển số: {BienSo}, Năm đăng ký: {NamDangKy}, Thời hạn bảo hành: {TinhThoiHanBaoHanh()}");
    }

    public abstract int TinhThoiHanBaoHanh();
}

class XeDien : XeMay
{
    public int DungLuongPin { get; set; }

    public XeDien() { }

    public XeDien(string bienSo, int namDangKy, int dungLuongPin)
        : base(bienSo, namDangKy)
    {
        DungLuongPin = dungLuongPin;
    }

    public override void NhapThongTin()
    {
        base.NhapThongTin();
        Console.Write("Nhập dung lượng pin: ");
        DungLuongPin = int.Parse(Console.ReadLine());
    }

    public override int TinhThoiHanBaoHanh()
    {
        return NamDangKy + 3;
    }
}

class XeXang : XeMay
{
    public int DungTichBinhXang { get; set; }

    public XeXang() { }

    public XeXang(string bienSo, int namDangKy, int dungTichBinhXang)
        : base(bienSo, namDangKy)
    {
        DungTichBinhXang = dungTichBinhXang;
    }

    public override void NhapThongTin()
    {
        base.NhapThongTin();
        Console.Write("Nhập dung tích bình xăng: ");
        DungTichBinhXang = int.Parse(Console.ReadLine());
    }

    public override int TinhThoiHanBaoHanh()
    {
        return NamDangKy + 2;
    }
}

class Program
{
    static void Main()
    {
        List<XeMay> danhSachXe = new List<XeMay>();

        Console.Write("Nhập số lượng xe máy (1 < n < 20): ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Nhập thông tin xe thứ {i + 1}:");
            Console.Write("Chọn loại xe (1 - Xe điện, 2 - Xe xăng): ");
            int loaiXe = int.Parse(Console.ReadLine());

            XeMay xe;

            if (loaiXe == 1)
            {
                xe = new XeDien();
            }
            else
            {
                xe = new XeXang();
            }

            xe.NhapThongTin();
            danhSachXe.Add(xe);
        }

        Console.WriteLine("\nThông tin các xe đã nhập:");
        foreach (var xe in danhSachXe)
        {
            xe.XuatThongTin();
        }

        int namHienTai = DateTime.Now.Year;
        int soLuongXeHetBaoHanh = 0;

        foreach (var xe in danhSachXe)
        {
            if (namHienTai > xe.TinhThoiHanBaoHanh())
            {
                soLuongXeHetBaoHanh++;
            }
        }

        Console.WriteLine($"\nSố lượng xe hết thời hạn bảo hành: {soLuongXeHetBaoHanh}");
    }
}
