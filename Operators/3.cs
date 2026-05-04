using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Operators
{
    internal class _3
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap quang duong: ");
            double d = double.Parse(Console.ReadLine());

            Console.Write("Nhap gio: ");
            int h = int.Parse(Console.ReadLine());

            Console.Write("Nhap phut: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Nhap giay: ");
            int s = int.Parse(Console.ReadLine());

            double t = h + m / 60.0 + s / 3600.0;

            double km = d / t;
            double mile = (d * 0.621371) / t;

            Console.WriteLine("km/h = " + km);
            Console.WriteLine("miles/h = " + mile);
        }
    }
}
