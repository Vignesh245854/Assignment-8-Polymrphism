using LengthSystem.Model;

namespace LengthSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter feet: ");
            int feet = int.Parse(Console.ReadLine());

            Console.Write("Enter inches: ");
            int inches = int.Parse(Console.ReadLine());

            Height h1 = new Height(feet, inches);

            Console.WriteLine("\nOriginal Height:");
            h1.Display();

            // Using overloaded + operator
            h1 = +h1;

            Console.WriteLine("\nAfter applying + operator:");
            h1.Display();

            Console.ReadLine();
        }
    }
}