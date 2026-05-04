using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _6
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so a: ");
            int a = int.Parse(Console.ReadLine());
            double sum = 0;
            for (int i = 1; i <= a; i++)
            {
                double j = 1.0 / i;

                Console.Write($"1/{i}");
                if (i < a)
                    Console.Write(" + ");
                sum += j;
            }
            Console.WriteLine(" = " + sum);
        }
    }
}
