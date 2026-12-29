using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter number 1: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter number 2: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.Write("Addition = +\r\nSubtraction = - \r\nMultiplication = *\r\nDivision = /\r\nPlease choose an operation: ");
            char operation = char.Parse(Console.ReadLine());

            switch (operation)
            {
                case '+':
                    Console.WriteLine(num1 + num2);
                    break;
                case '-':
                    Console.WriteLine(num1 - num2);
                    break;
                case '*':
                    Console.WriteLine(num1 * num2);
                    break;
                case '/':
                    if (num2 == 0)
                    {
                        Console.WriteLine("Cannot divide by zero");
                    }
                    else
                    {
                        Console.WriteLine(num1 / num2);
                    }
                    break;
                default:
                    Console.WriteLine("Please enter a valid operation");
                    break;
            }
        }
    }
}
