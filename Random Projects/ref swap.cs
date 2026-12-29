using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int a = 5;
            int b = 10;

            Console.WriteLine($"Before Swap: a: {a} b: {b}");

            Swap(ref a, ref b);

            Console.WriteLine($"After Swap: a: {a} b: {b}");
        }

        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    }
}
