using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            int[,] matrix = new int[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Please enter column({i}) row({j}): ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }

            for (int i = 0; i < 3; i++)

            {

                for (int j = 0; j < 3; j++)

                {

                    Console.Write(matrix[i, j] + " ");

                }

                Console.WriteLine();

            }

            int diagsum = 0;
            for (int i = 0; i < 3; i++)
            {
                int rowsum = 0;
                for (int j = 0; j < 3; j++)
                {
                    rowsum += matrix[i, j];
                    if (i == j)
                    {
                        diagsum += matrix[i, j];
                    }
                }

                Console.WriteLine($"Sum of row({i}): {rowsum}");
            }
            Console.WriteLine($"Diagonal sum: {diagsum}");

        }
    }
}
