int sum = 0;
int count = 0;

while (true)
{
    Console.Write("Please enter a number: ");
    int num = int.Parse(Console.ReadLine());

    if (num == -1)
    {
        break;
    }
    count++;
    sum += num;
}

if (count > 0)
{
    double average = (double)sum / count;
    Console.WriteLine($"Count: {count}, Sum: {sum}, Average: {average}");
}
else
{
    Console.WriteLine("No numbers were entered.");
}
