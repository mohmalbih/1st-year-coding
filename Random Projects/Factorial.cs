using System;
using System.Reflection.Metadata;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            Console.Write("Please enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int factorial = 1;

            if (num < 0)
            {
                Console.WriteLine("No factorial for negative numbers");
            }
            else
            {
                for (int i = num; i >= 1; i--)
                {
                    factorial *= i;
                }

                Console.WriteLine($"{num}! is: {factorial}");
            }
        }
    }
}
