using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_bai1
{
    class Program
    {
        //bai 1.1
        static void Bai1_1 (){
            //khai bao
            string hoten;
            DateTime ngaysinh;
            bool gtnam;
            //nhap du lieu
            Console.Write("Nhap ho ten: ");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh: ");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            Console.Write("Nhap gioi tinh (true - nam, false - nu): ");
            gtnam = Convert.ToBoolean(Console.ReadLine());
            //Xuat du lieu
            if (gtnam)
                Console.WriteLine($"{hoten}\t{ngaysinh.ToShortDateString()}\tNam");
            else
                Console.WriteLine($"{hoten}\t{ngaysinh.ToShortDateString()}\tNu");
        }

        static void Bai1_2()
        {
            //khai bao
            string hoten;
            DateTime ngaysinh;
            //nhap du lieu
            Console.Write("Nhap ho ten: ");
            hoten = Console.ReadLine();
            Console.Write("Nhap ngay sinh: ");
            ngaysinh = Convert.ToDateTime(Console.ReadLine());
            //tinhtuoi
            int tuoi = DateTime.Today.Year - ngaysinh.Year;
            //Xuat du lieu
            Console.WriteLine($"{hoten}\t{tuoi}");
        }
        static void Bai1_3()
        {
            byte sogio;
            float luong,tienluong;
            Console.Write("Nhap so gio lam: ");
            while (!byte.TryParse(Console.ReadLine(), out sogio) || sogio > 24)
                Console.Write("Nhap lai so gio lam: ");
            Console.Write("Nhap luong 1 gio lam: ");
            while(!float.TryParse(Console.ReadLine(), out luong) || luong < 0 || luong > 50)
                Console.Write("Nhap lai luong 1 gio lam: ");
            //tinh tien luong
            if (sogio <= 8)
                tienluong = sogio * luong;
            else
                tienluong = 8 * luong + (sogio - 8) * luong * 1.5f;
            Console.Write("Tien luong 1 ngay la {0}", tienluong);
        }
        static void Bai1_4()
        {
            int a, b;
            char c;
            float? kq = null;
            Console.Write("Nhap so nguyen thu 1: ");
            while (!int.TryParse(Console.ReadLine(), out a))
                Console.Write("Nhap lai so nguyen thu 1: ");
            Console.Write("Nhap so nguyen thu 2: ");
            while (!int.TryParse(Console.ReadLine(), out b))
                Console.Write("Nhap lai so nguyen thu 2: ");
            Console.Write("Nhap ki hieu phep toan (+,-,*,/): ");
            while(!char.TryParse(Console.ReadLine(),out c)||(c!='+' && c!='-' && c!='*' && c!='/'))
                Console.Write("Nhap lai ki hieu phep toan (+,-,*,/): ");
            switch (c)
            {
                case '+': kq = a + b; break;
                case '-': kq = a - b; break;
                case '*': kq = a * b; break;
                case '/': if (b != 0)
                        kq = (float)a / b;
                    else Console.Write("loi chia 0!");
                    break;
            }
            Console.WriteLine($"{a} {c} {b}  = {kq}");
        }
        static void Bai1_5()
        {
            string pass;
            byte count = 0;
            do
            {
                Console.Write("Nhap mat khau: ");
                pass = Console.ReadLine();
                count++;
                if (pass == "123")
                {
                    Console.WriteLine("Dang nhap thanh cong!");
                    break;
                }
                else
                    Console.WriteLine("Mat khau khong hop le!");
            } while (count < 3);
        }

        //Bai1_6
        static bool KTBoi(int x, int y)
        {
            return (x % y == 0);
        }

        static void HoanDoi (ref int x, ref int y)
        {
            int z = x;
            x = y;
            y = z;
        }
        //Uoc chung lon nhat
        static int UCLN (int a, int b)
        {
            while (b != 0)
            {
                int tmp = b;
                b = a % b;
                a = tmp;
            }
            return (a < 0) ? -a : a;
        }
        static void Bai1_6()
        {
            int a, b;
            Console.Write("Nhap 2 so nguyen: ");
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            if (KTBoi(a, b))
                Console.WriteLine($"{a} la boi so cua {b}");
            else
                Console.WriteLine($"{a} khong phai la boi so cua {b}");
            HoanDoi(ref a, ref b);
            Console.WriteLine("Sau hoan doi a={0}, b={1}", a, b);
            Console.WriteLine($"Uoc chung lon nhat cua {a} va {b} la: {UCLN(a, b)}");
        }

        static void Bai1_7()
        {
            int n;
            int[] a;
            Console.Write("Nhap so phan tu cua day so: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 3 || n > 20)
                Console.Write("Nhap lai so phan tu cua day so: ");
            a = new int[n];//khoitao
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[i]: ");
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            //sapxep
            for (int i = 0; i < n; i++)
            {
                for(int j = i + 1; j < n; j++)
                {
                    if (a[i] > a[j])
                        HoanDoi(ref a[i], ref a[j]);
                }
            }
            //Xuatmang
            Console.WriteLine("Day so sau khi sap xep tang dan la: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write("\t{0}", a[i]);
            }
            Console.WriteLine();
        }

        static void Bai1_8()
        {
            int n;
            Console.Write("Nhap nam can kiem tra nhuan: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Nhap lai nam can kiem tra nhuan (>0): ");
            if ((n % 400 == 0) || ((n % 4 == 0) && (n % 100 != 0)))
                Console.WriteLine("{0} la nam nhuan!",n);
            else
                Console.WriteLine("{0} khong la nam nhuan!", n);
        }

        static void Bai1_9()
        {
            char kt;
            do
            {
                Console.Write("Nhap vao mot ki tu: ");
                string userkt = Console.ReadLine();
                if (userkt.Length == 1)
                {
                    kt = userkt[0];
                }
                else
                {
                    kt = '\0';
                    Console.WriteLine("Nhap lai mot ki tu: ");
                }
            } while (kt == '\0');

            switch (kt)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                case 'A':
                case 'E':
                case 'I':
                case 'O':
                case 'U':
                    Console.WriteLine($"{kt} la nguyen am");
                    break;
                case char c when (c >= '0' && c <= '9'):
                    Console.WriteLine($"{kt} la chu so");
                    break;
                default:
                    Console.WriteLine($"{kt} la phu am");
                    break;
            }

        }

        static void Bai1_10()
        {
            int n, p;
            float m;
            Console.Write("Nhap so nam: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Nhap lai nam (>0): ");
            Console.Write("Nhap so dan so: ");
            while (!int.TryParse(Console.ReadLine(), out p) || p <= 0)
                Console.Write("Nhap lai so dan so (>0): ");
            Console.Write("Nhap ti le tang dan so hang nam: ");
            while (!float.TryParse(Console.ReadLine(), out m) || m <= 0)
                Console.Write("Nhap lai ti le tang dan so hang nam: (>0): ");
            float kq = p;
            for (int i = 0; i < n; i++)
            {
                kq += kq * (m / 100);
            }
            Console.WriteLine("Dan so sau {0} nam la: {1}", n, kq);
        }

        static void Bai1_11()
        {
            Console.WriteLine("Ket qua chay cua cac chuong trinh la: ");
            Console.WriteLine("\ta. 15, 10");
            Console.WriteLine("\tb. 15, 10");
            Console.WriteLine("\tc. 5");
            Console.WriteLine("\td. false");
            Console.WriteLine("\te. 1");
        }
        static void Main(string[] args)
        {
            byte chon;
            while (true)
            {
                Console.Write("Chon chay bai thu: ");
                chon = byte.Parse(Console.ReadLine());
                if ((chon > 11)) break;
                switch (chon)
                {
                    case 1: Bai1_1(); break;
                    case 2: Bai1_2(); break;
                    case 3: Bai1_3(); break;
                    case 4: Bai1_4(); break;
                    case 5: Bai1_5(); break;
                    case 6: Bai1_6(); break;
                    case 7: Bai1_7(); break;
                    case 8: Bai1_8(); break;
                    case 9: Bai1_9(); break;
                    case 10: Bai1_10(); break;
                    case 11: Bai1_11(); break;
                }
            }
            Console.ReadKey();

        }
    }
}
