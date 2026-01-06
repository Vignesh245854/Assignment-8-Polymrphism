using AreaOfRectangle.Model;

namespace AreaOfRectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] rectangles = new Shape[2];

            for (int i = 0; i < rectangles.Length; i++)
            {
                Console.WriteLine($"Enter x and y for Rectangle {i + 1}:");
                double x = Convert.ToDouble(Console.ReadLine());
                double y = Convert.ToDouble(Console.ReadLine());

                if (x > 0 && y > 0)
                {
                    rectangles[i] = new Rectangle(x, y);
                }
                else
                {
                    Console.WriteLine("Invalid input. Using default rectangle.");
                    rectangles[i] = new Rectangle();
                }
            }

            Console.WriteLine("\nRectangle Areas:");
            for (int i = 0; i < rectangles.Length; i++)
            {
                Console.WriteLine($"Rectangle {i + 1} Area: {rectangles[i].GetArea()}");
            }
        }
    }
}