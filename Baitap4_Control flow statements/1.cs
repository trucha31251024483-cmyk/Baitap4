using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _1
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap canh thu nhat: ");
           double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap canh thu hai: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap canh thu ba: ");
            double c = double.Parse(Console.ReadLine());
            if (a == b && b == c)
            {
                Console.WriteLine("Tam giac deu");
            }
            else if (a == b || a == c || b == c)
            {
                Console.WriteLine("Tam giac can");
            }
            else
            {
                Console.WriteLine("Tam giac thuong");
            }
        }
    }
}
