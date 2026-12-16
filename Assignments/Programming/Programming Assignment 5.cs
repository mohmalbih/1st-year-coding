namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //question 1
            Console.Write("Please Enter a x: ");
            float x = float.Parse(Console.ReadLine());

            Console.Write("Please Enter n: ");
            int k = int.Parse(Console.ReadLine());

            float sum = 0f;

            for (int n = 0; n <= k; n++)
            {
                float power = (float)Math.Pow(x, n);

                // in case using Math.Pow is not allowed I used a loop for the power too
                //float power = 1f;
                //for (int j = 1; j <= n; j++)
                //{
                //    power *= x;
                //}

                float factorial = 1f;
                for (int i = 1; i <= n; i++)
                {
                    factorial *= i;
                }

                sum += power / factorial;
            }

            Console.WriteLine($"e^{x} while n = {k}: {sum}");

            //question 2
            int sum = 0;

            for (int k = 1; k <= 5; k++)
            {
                for (int n = 1; n <= 4; n++)
                {
                    sum += k * n;
                }
            }

            Console.WriteLine(sum);

            //question 3
            for (int x = 1; x <= 10; x++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    Console.WriteLine($"{x} * {y} = {x * y}");
                }
                Console.WriteLine();
            }

            //question 4
            Console.Write("Enter the number you want to stop at: ");
            int n = int.Parse(Console.ReadLine());

            int term1 = 0;
            int term2 = 1;

            for (int i = 0; i < n; i++)
            {
                Console.Write($"{term1} ");

                int next = term1 + term2;
                term1 = term2;
                term2 = next;
            }

            //question 5
            for (int rows = 1; rows <= 7; rows++)
            {
                for (int cols = 7; cols >= rows; cols--)
                {
                    Console.Write(" ");
                }

                for (int stars = 1; stars <= 2 * rows - 1; stars++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            for (int rows = 7; rows >= 1; rows--)
            {
                for (int cols = 7; cols >= rows; cols--)
                {
                    Console.Write(" ");
                }

                for (int stars = 1; stars <= 2 * rows - 1; stars++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            for (int rows = 1; rows <= 7; rows++)
            {
                for (int cols = 7; cols >= rows; cols--)
                {
                    Console.Write(" ");
                }

                for (int stars = 1; stars <= 2 * rows - 1; stars++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            for (int rows = 6; rows >= 1; rows--)
            {
                for (int cols = 7; cols >= rows; cols--)
                {
                    Console.Write(" ");
                }

                for (int stars = 1; stars <= 2 * rows - 1; stars++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }
    }
}
