using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int a = 214;
            int b = 123;
            int c = 16;

            int max = (a > b) ? (a > c ? a : c) : (b > c ? b : c);

            Console.WriteLine(max);
        }
    }
}
