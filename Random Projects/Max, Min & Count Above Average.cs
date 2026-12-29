using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int n;
            while (true)
            {
                Console.Write("how many numbers: ");
                n = int.Parse(Console.ReadLine());

                if (n <= 0)
                {
                    Console.WriteLine("Please choose a valid length");
                }
                else
                {
                    break;
                }
            }

            double[] nums = new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter Number {i + 1}: ");
                nums[i] = double.Parse(Console.ReadLine());
            }

            double max = nums[0];
            double min = nums[0];
            double sum = 0;

            foreach (double num in nums)
            {
                sum += num;

                if (num >= max)
                {
                    max = num;
                }

                if (num <= min)
                {
                    min = num;
                }
            }

            double average = sum / n;
            int avgcount = 0;

            foreach (double num in nums)
            {
                if (num > average)
                {
                    avgcount += 1;
                }
            }


            Console.WriteLine($"Minimum: {min}");
            Console.WriteLine($"Maximum: {max}");
            Console.WriteLine($"Average: {sum}/{n} = {average}");
            Console.WriteLine($"Elements greater than average: {avgcount}");
        }
    }
}
