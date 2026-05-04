using System;
using System.Collections.Generic;
using System.Text;

namespace BTCSDL_Ha_Thanh_Truc.Operators
{
    internal class _2
    {
        static void Main(string[] args)
        {
            int x, y;

            for (y = -5; y <= 5; y++)
            {
                x = y * y + 2 * y + 1;

                Console.WriteLine("y = " + y + " , x = " + x);
            }
        }
    }
}
