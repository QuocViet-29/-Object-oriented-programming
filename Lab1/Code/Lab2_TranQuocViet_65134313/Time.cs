using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    internal class Time
    {
        //cac thuoc tinh - field, attribute
        int hour, minute, second;
        //phuong thuc khoi tao

        //Time() phương thức khởi tạo không tham số, gán hour, minute, second bằng 0
        public Time()
        {
            hour = 0;
            minute = 0;
            second = 0;
        }
        //Time(int h, int m, int s) phương thức khởi tạo có tham số, gánhour bằng h, minute bằng m, second bằng s.

        public Time(int hour, int minute, int second)
        {
            this.hour = hour;
            this.minute = minute;
            this.second = second;
        }
        // dong goi thuoc tinh - properties
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        // truy nhap thuoc tinh hour
        public int Get_Hour() { return hour; }
        public void Set_Hour(int h) { hour = h; }
        //hien thi 
        public void Show()
        {
            Console.WriteLine($"{hour}:{minute}:{second}");
        }

    }
}
