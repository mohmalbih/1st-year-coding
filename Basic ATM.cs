using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            const int valid_pin = 1234;
            int balance = 5000;

            Console.Write("Enter PIN: ");
            int pin = int.Parse(Console.ReadLine());

            if (pin == valid_pin)
            {
                Console.Write("Enter withdrawal amount: ");
                int withdraw = int.Parse(Console.ReadLine());

                if (balance >= withdraw)
                {
                    Console.WriteLine("Withdrawal successful");
                }
                else
                {
                    Console.WriteLine("Insufficient balance");
                }
            }
            else
            {
                Console.WriteLine("Wrong PIN");
            }
        }
    }
}
