using System;

namespace Assignment
{
    class MathAssignment
    {
        static void Main()
        {
            //Matrix 1
            Console.WriteLine("Matrix 1");
            Console.Write("Enter number of rows: ");
            int rows1 = int.Parse(Console.ReadLine());

            Console.Write("Enter number of columns: ");
            int columns1 = int.Parse(Console.ReadLine());

            double[,] matrix1 = new double[rows1, columns1];
            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < columns1; j++)
                {
                    Console.Write($"Please enter (row: {i}, column: {j}): ");
                    matrix1[i, j] = double.Parse(Console.ReadLine());
                }
            }
            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < columns1; j++)
                {
                    Console.Write($"{matrix1[i, j]} ");

                }
                Console.WriteLine();
            }

            Console.WriteLine();

            //Matrix 2
            Console.WriteLine("Matrix 2");
            Console.Write("Enter number of rows: ");
            int rows2 = int.Parse(Console.ReadLine());

            Console.Write("Enter number of columns: ");
            int columns2 = int.Parse(Console.ReadLine());

            double[,] matrix2 = new double[rows2, columns2];
            for (int i = 0; i < rows2; i++)
            {
                for (int j = 0; j < columns2; j++)
                {
                    Console.Write($"Please enter (row: {i}, column: {j}): ");
                    matrix2[i, j] = double.Parse(Console.ReadLine());
                }
            }
            for (int i = 0; i < rows2; i++)
            {
                for (int j = 0; j < columns2; j++)
                {
                    Console.Write($"{matrix2[i, j]} ");

                }
                Console.WriteLine();
            }

            Console.WriteLine();

            //Operations
            while (true)
            {
                
                Console.Write("1. Addition\r\n2. Multiplication\r\n3. Transpose\r\n4. Symmetric check\r\n5. Exit\r\nPlease choose an operation: ");
                int operation = int.Parse(Console.ReadLine());
                Console.WriteLine();

                //Addition
                if (operation == 1)
                {
                    if (rows1 == rows2 && columns1 == columns2)
                    {
                        Console.WriteLine("Sum: ");
                        for (int i = 0; i < rows1; i++)
                        {
                            for (int j = 0; j < columns1; j++)
                            {
                                double sum = matrix1[i, j] + matrix2[i, j];
                                Console.Write($"{sum} ");
                            }
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Matrices must be the same size to perform Addition");
                    }
                    Console.WriteLine();
                }

                //Multiplication
                else if (operation == 2)
                {
                    if (columns1 == rows2)
                    {
                        double[,] multiplication = new double[rows1, columns2];
                        for (int i = 0; i < rows1; i++)
                        {
                            for (int j = 0; j < columns2; j++)
                            {
                                for (int k = 0; k < columns1; k++)
                                {
                                    multiplication[i, j] += matrix1[i, k] * matrix2[k, j];
                                }
                            }
                        }

                        Console.WriteLine("Multiplication result: ");

                        for (int i = 0; i < rows1; i++)
                        {
                            for (int j = 0; j < columns2; j++)
                            {
                                Console.Write($"{multiplication[i, j]} ");
                            }
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Inner sizes must match to perform multiplication");
                    }
                    Console.WriteLine();
                }

                //Transpose
                else if (operation == 3)
                {
                    Console.Write("On which matrix? (1 or 2): ");
                    int transpose = int.Parse(Console.ReadLine());

                    if (transpose == 1)
                    {
                        double[,] transpose1 = new double[columns1, rows1];
                        for (int i = 0; i < columns1; i++)
                        {
                            for (int j = 0; j < rows1; j++)
                            {
                                transpose1[i, j] = matrix1[j, i];
                            }
                        }
                        for (int i = 0; i < columns1; i++)
                        {
                            for (int j = 0; j < rows1; j++)
                            {
                                Console.Write($"{transpose1[i, j]} ");
                            }
                            Console.WriteLine();
                        }
                    }
                    else if (transpose == 2)
                    {
                        double[,] transpose2 = new double[columns2, rows2];
                        for (int i = 0; i < columns2; i++)
                        {
                            for (int j = 0; j < rows2; j++)
                            {
                                transpose2[i, j] = matrix2[j, i];
                            }
                        }
                        for (int i = 0; i < columns2; i++)
                        {
                            for (int j = 0; j < rows2; j++)
                            {
                                Console.Write($"{transpose2[i, j]} ");
                            }
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid option");
                    }
                    Console.WriteLine();
                }

                //Symmetric Check
                else if (operation == 4)
                {
                    Console.Write("On which matrix? (1 or 2): ");
                    int symmetry = int.Parse(Console.ReadLine());

                    if (symmetry == 1)
                    {
                        if (rows1 != columns1)
                        {
                            Console.WriteLine("Matrix 1 must be square (rows == columns) to be symmetric.");
                        }
                        else
                        {
                            bool symmetric = true;

                            for (int i = 0; i < rows1; i++)
                            {
                                for (int j = 0; j < columns1; j++)
                                {
                                    if (matrix1[i, j] != matrix1[j, i])
                                    {
                                        symmetric = false;
                                        break;
                                    }
                                }
                                if (symmetric == false)
                                {
                                    break;
                                }
                            }
                            if (symmetric == true)
                            {
                                Console.WriteLine("This matrix is symmetric");
                            }
                            else
                            {
                                Console.WriteLine("This matrix is not symmetric");
                            }
                        }
                    }
                    else if (symmetry == 2)
                    {
                        if (rows2 != columns2)
                        {
                            Console.WriteLine("Matrix 2 must be square (rows == columns) to be symmetric.");
                        }
                        else
                        {
                            bool symmetric = true;

                            for (int i = 0; i < columns2; i++)
                            {
                                for (int j = 0; j < rows2; j++)
                                {
                                    if (matrix2[i, j] != matrix2[j, i])
                                    {
                                        symmetric = false;
                                        break;
                                    }
                                }
                                if (symmetric == false)
                                {
                                    break;
                                }
                            }
                            if (symmetric == true)
                            {
                                Console.WriteLine("This matrix is symmetric");
                            }
                            else
                            {
                                Console.WriteLine("This matrix is not symmetric");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid option");
                    }
                    Console.WriteLine();
                }
                
                //Exiting
                else if (operation == 5)
                {
                    Console.WriteLine("Exiting Program...");
                    break;
                }
                else
                {
                    Console.WriteLine("Please choose a valid operation (1-5)");
                }
            }
        }
    }
}
