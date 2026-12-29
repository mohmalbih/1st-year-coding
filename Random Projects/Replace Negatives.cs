using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int[] arr = { 1, -5, 10, -20, -15 };
            int replaced = ReplaceNegatives(arr);

            foreach (int num in arr)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine($"Count : {replaced}");
        }

        static int ReplaceNegatives(int[] arr)
        {
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0)
                {
                    arr[i] = 0;
                    count++;
                }
            }
            return count;
        }
    }
}
