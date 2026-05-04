using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _4
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so dong: ");
            int a = int.Parse(Console.ReadLine());
            for (int i = 1; i <= a; i++)
            {
                for (int j = 1; j <= i; j++)
                { Console.Write(j); }
                Console.WriteLine();
            }
        }
    }
}
