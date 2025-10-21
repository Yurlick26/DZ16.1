using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        double a = double.Parse(Console.ReadLine()); 

        Console.Write("Enter the second number (divisor): ");
        double b = double.Parse(Console.ReadLine()); 

        if (b == 0)
        {
            Console.WriteLine("Error: Cannot divide by zero!");
        }
        else
        {
            double result = a / b;
            Console.WriteLine($"Result: {result}");
        }
    }
}
