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

            bool prime = true;

            if (num <= 1)
            {
                prime = false;
            }

            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    prime = false;
                    break;
                }
            }
            
            if (prime)
            {
                Console.WriteLine($"{num} is prime");
            }
            else
            {
                Console.WriteLine($"{num} isn't prime");
            }
        }
    }
}
