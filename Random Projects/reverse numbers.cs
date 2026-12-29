using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            Console.Write("Please enter a number: ");
            int num = int.Parse(Console.ReadLine());

            bool negative = num < 0;
            int posnum = Math.Abs(num);

            int reverse = 0;
            int sum = 0;

            while (posnum > 0)
            {
                int digit = posnum % 10;
                sum += digit;
                reverse = reverse * 10 + digit;
                posnum /= 10;
            }

            if (negative)
            {
                reverse = -reverse;
            }

            Console.WriteLine($"Sum: {sum}, Reversed: {reverse}");
        }
    }
}
