using System;

namespace Studying
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter number of students: ");
            int n = int.Parse(Console.ReadLine());

            while (n <= 0)
            {
                Console.WriteLine("Please enter a valid amount");
            }

            double[] grades = ReadGrades(n);

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Student {i + 1}: ");
                Console.WriteLine($"Score: {grades[i]}");
                string letter = GetLetterGrade(grades[i]);
                Console.WriteLine($"Rating: {letter}");

                Console.WriteLine();
            }

            double average = GetAverage(grades);
            Console.WriteLine($"Class Average: {average}");
        }

        static double[] ReadGrades(int n)
        {
            double[] grades = new double[n];
            int i = 0;
            do
            {
                Console.Write($"Please enter grade for student {i + 1} (0-100): ");
                double grade = double.Parse(Console.ReadLine());

                if (grade > 100 || grade < 0)
                {
                    Console.WriteLine("Please enter a valid grade (0-100)");
                    continue;
                }

                grades[i] = grade;
                i++;
            }
            while (i < n);
            return grades;
        }

        static double GetAverage(double[] grades)
        {
            int count = grades.Length;
            double sum = 0;
            foreach (double grade in grades)
            {
                sum += grade;
            }
            double average = sum / count;
            return average;
        }

        static string GetLetterGrade(double score)
        {
            if (score >= 90)
            {
                return "Excellent";
            }
            else if (score >= 80)
            {
                return "Well Done";
            }
            else if (score >= 70)
            {
                return "Good";
            }
            else if (score >= 50)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }
    }
}
