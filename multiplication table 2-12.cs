using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            for (int i = 2; i <= 12; i++)
            {
                for (int j = 1; j <=10; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
                Console.WriteLine();
            }
        }
    }
}
