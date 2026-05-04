using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4_Control_flow_statements
{
    internal class _8
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so: ");
            int a = int.Parse(Console.ReadLine());
            int b = 0;
            for (int i = 1; i <= a; i++ )
            {
                if (a % i == 0)
                {
                    b++;
                } 
            }
            if (b== 2)
            { Console.WriteLine("La so nguyen to"); }
            else
            { Console.WriteLine(" Khong la so nguyen to"); }
        }
    }
}
