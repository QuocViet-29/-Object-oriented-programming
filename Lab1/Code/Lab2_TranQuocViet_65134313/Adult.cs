using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_TranQuocViet_65134313
{
    internal class Adult
    {
        string hoTen;
        double canNang;
        double chieuCao;

        public Adult()//khoi tao khong co tham so
        {
            hoTen = "Tran Thi Thanh Xuan";
            canNang = 50;
            chieuCao = 1.6;
        }
        public Adult(string hoTen, double canNang, double chieuCao)//khoi tao co tham so
        {
            this.hoTen = hoTen;
            this.canNang = canNang;
            this.chieuCao = chieuCao;
        }
        public Adult(Adult a)//khoi tao sao chep
        {
            hoTen = a.hoTen;
            canNang = a.canNang;
            chieuCao = a.chieuCao;
        }
        public double BMI()
        {
            return canNang / (chieuCao * chieuCao);
        }
        public void Xuat()
        {
            Console.WriteLine($"Ho ten: {hoTen}");
            Console.WriteLine($"Can nang: {canNang}");
            Console.WriteLine($"Chieu cao: {chieuCao}");
            double bmi = BMI();
            Console.WriteLine($"Chi so BMI: {bmi:F2}");
            //tinh trang suc khoe
            if (bmi < 18.5)
            {
                Console.WriteLine("Thieu can");
                Console.WriteLine($"Ban can tang it nhat {18.5 * (chieuCao * chieuCao) - canNang:F2} kg de co suc khoe tot");
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                Console.WriteLine("Binh thuong");
            }
            else if (bmi >= 25 && bmi < 30)
            {
                Console.WriteLine("Thua can");
                Console.WriteLine($"Ban can giam it nhat {canNang - 24.9 * (chieuCao * chieuCao):F2} kg de co suc khoe tot");
            }
            else
            {
                Console.WriteLine("Beo phi");
                Console.WriteLine($"Ban can giam it nhat {canNang - 24.9 * (chieuCao * chieuCao):F2} kg de co suc khoe tot");
            }
        }
    }
}
