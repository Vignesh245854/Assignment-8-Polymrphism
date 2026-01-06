using GeomatricalSystems.Model;

namespace GeomatricalSystems
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Base class reference
            GeometricFigure figure;

            Console.WriteLine("Choose Figure:");
            Console.WriteLine("1. Rectangle");
            Console.WriteLine("2. Square");
            Console.WriteLine("3. Circle");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    figure = new RectangleFigure();
                    break;

                case 2:
                    figure = new SquareFigure();
                    break;

                case 3:
                    figure = new CircleFigure();
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    return;
            }

            // Access through base class reference
            figure.Accept();
            figure.Display();
            Console.WriteLine($"Area = {figure.Area():F2}");

            Console.ReadLine();
        }
    }
}