using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _3
    { static void Main(string[] args)
        {
            Console.Write("Nhap so a: ");
            int a = int.Parse(Console.ReadLine());
            for (int i = 0; i <= 10; i++)
            {
                int b = a * i;
                Console.WriteLine($"{a} * {i} = {b} ");
            }    
        }
    }
}
