using System;

namespace Library.ApplicationCore
{
    public class Calculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new System.DivideByZeroException("Cannot divide by zero.");
            return a / b;
        }

        public long Factorial(int n)
        {
            if (n < 0)
                throw new System.ArgumentException("Factorial is not defined for negative numbers.");
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new Calculator();
            Console.WriteLine("2 + 3 = " + calculator.Add(2, 3));
            // Add more interactive code as needed
        }
    }
}
