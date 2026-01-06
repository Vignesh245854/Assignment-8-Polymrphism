using Shape.Model;

namespace Shape
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Model.Shape shape = new Model.Shape();

            Console.WriteLine("Choose Shape:");
            Console.WriteLine("1. Cube");
            Console.WriteLine("2. Sphere");
            Console.WriteLine("3. Cylinder");
            Console.WriteLine("4. Cone");
            Console.WriteLine("5. Default (Cube size 10)");

            int choice = int.Parse(Console.ReadLine());
            double volume = 0;

            switch (choice)
            {
                case 1:
                    Console.Write("Enter side: ");
                    int side = int.Parse(Console.ReadLine());
                    volume = shape.Volume(side);
                    break;

                case 2:
                    Console.Write("Enter radius: ");
                    double r = double.Parse(Console.ReadLine());
                    volume = shape.Volume(r);
                    break;

                case 3:
                    Console.Write("Enter radius: ");
                    double cr = double.Parse(Console.ReadLine());
                    Console.Write("Enter height: ");
                    double ch = double.Parse(Console.ReadLine());
                    volume = shape.Volume(cr, ch, ShapeType.Cylinder);
                    break;

                case 4:
                    Console.Write("Enter radius: ");
                    double cor = double.Parse(Console.ReadLine());
                    Console.Write("Enter height: ");
                    double coh = double.Parse(Console.ReadLine());
                    volume = shape.Volume(cor, coh, ShapeType.Cone);
                    break;

                case 5:
                    volume = shape.Volume();
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    return;
            }

            Console.WriteLine($"\nVolume = {volume:F2}");
            Console.ReadLine();
        }
    }
}