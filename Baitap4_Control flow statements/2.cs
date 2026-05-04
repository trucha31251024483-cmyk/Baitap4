using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _2
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so nguyen thu nhat: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 2: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 3: ");
            double c = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 4: ");
            double d = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 5: ");
            double e = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 6: ");
            double f = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 7: ");
            double g = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 8: ");
            double h = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 9: ");
            double i = double.Parse(Console.ReadLine());
            Console.Write("Nhap so nguyen thu 10: ");
            double k = double.Parse(Console.ReadLine());
            double sum = a + b + c + d + e + f + g + h + i + k;
            double average = sum / 10;
            Console.WriteLine("Tong cua 10 so la: " + sum);
            Console.WriteLine("Trung binh cong cua 10 so la: " + average);
        }
    }
}
