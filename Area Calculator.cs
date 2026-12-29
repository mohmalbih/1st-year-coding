using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            double circle = Area(5.32);
            double rectangle = Area(3.45, 6.34);
            int square = Area(5);

            Console.WriteLine($"Circle: {circle}, Rectangle: {rectangle}, Square: {square}");
        }

        static double Area(double radius)
        {
            const double pi = 3.14;
            double area = pi * Math.Pow(radius, 2);
            return area;
        }

        static double Area(double width, double height)
        {
            double area = width * height;
            return area;
        }

        static int Area(int side)
        {
            int area = side * side;
            return area;
        }
    }
}
