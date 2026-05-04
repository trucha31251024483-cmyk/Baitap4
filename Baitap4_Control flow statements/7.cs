using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Baitap4
{
    internal class _7
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so bat dau: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhap so ket thuc: ");
            int b = int.Parse(Console.ReadLine());
            for (int n = a; n <= b; n++)
            {
                int sum = 0;

                for (int i = 1; i < n; i++) // từ 1 đến n-1
                {
                    if (n % i == 0)
                    {
                        sum += i;
                    }
                }

                if (sum == n)
                {
                    Console.Write(n + " ");
                }
            }
        }
    }
}
