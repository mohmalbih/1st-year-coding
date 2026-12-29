using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter Seconds: ");
            int totalseconds = Convert.ToInt32(Console.ReadLine());

            int hours = totalseconds / 3600;
            int rseconds = totalseconds % 3600;
            int minutes = rseconds / 60;
            int seconds = rseconds % 60;

            Console.WriteLine($"{hours} hour(s) {minutes} minute(s) {seconds} second(s)");
        }
    }
}
