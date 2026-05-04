using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Operators
{
    internal class _5
    {
        static void Main()
        {
            Console.Write("Nhap 1 ky tu: ");
            char c = char.Parse(Console.ReadLine());

            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u' ||
                c == 'A' || c == 'E' || c == 'I' || c == 'O' || c == 'U')
            {
                Console.WriteLine("Nguyen am");
            }
            else if (c >= '0' && c <= '9')
            {
                Console.WriteLine("Chu so");
            }
            else
            {
                Console.WriteLine("Ky hieu khac");
            }
        }
    }
}
