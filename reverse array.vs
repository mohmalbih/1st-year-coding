using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int[] a = { 10, 20, 30, 40, 50 };

            int[] b = new int[a.Length];

            for (int i = 0; i < b.Length; i++)
            {
                b[i] = a[a.Length - 1 - i];
            }

            foreach (int num in b)
            {
                Console.WriteLine(num);
            }
        }
    }
}
