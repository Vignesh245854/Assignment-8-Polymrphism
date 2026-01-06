using ArithmaticCalculator.Model;

namespace ArithmaticCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of Math class
            MathOperations maths = new Maths();
            // Input numbers
            Console.WriteLine("Enter first number:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int b = Convert.ToInt32(Console.ReadLine());
            // Perform operations
            Console.WriteLine($"Addition: {maths.Add(a, b)}");
            Console.WriteLine($"Subtraction: {maths.Subtract(a, b)}");
            Console.WriteLine($"Multiplication: {maths.Multiply(a, b)}");
            Console.WriteLine($"Division: {maths.Divide(a, b)}");


            Console.ReadKey();
        }
    }
    
}