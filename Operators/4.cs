using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Operators
{
    internal class _4
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap ban kinh: ");
            double r = double.Parse(Console.ReadLine());

            double s = 4 * Math.PI * r * r;
            double v = (4.0 / 3.0) * Math.PI * r * r * r;

            Console.WriteLine("Dien tich be mat = " + s);
            Console.WriteLine("The tich = " + v);
        }
    }
}
