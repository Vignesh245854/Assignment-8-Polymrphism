using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeomatricalSystems.Model
{
    public class GeometricFigure
    {
        protected int sides;

        public virtual void Accept()
        {
            Console.Write("Enter number of sides: ");
            sides = int.Parse(Console.ReadLine());
        }

        public virtual void Display()
        {
            Console.WriteLine($"Number of sides: {sides}");
        }

        public virtual double Area()
        {
            return 0;
        }
    }

    // Rectangle class
    public class RectangleFigure : GeometricFigure
    {
        protected double length, breadth;

        public override void Accept()
        {
            sides = 4;
            Console.Write("Enter length: ");
            length = double.Parse(Console.ReadLine());
            Console.Write("Enter breadth: ");
            breadth = double.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("Rectangle");
            Console.WriteLine($"Sides: {sides}");
            Console.WriteLine($"Length: {length}, Breadth: {breadth}");
        }

        public override double Area()
        {
            return length * breadth;
        }
    }

    // Square class
    public class SquareFigure : GeometricFigure
    {
        private double side;

        public override void Accept()
        {
            sides = 4;
            Console.Write("Enter side of square: ");
            side = double.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("Square");
            Console.WriteLine($"Sides: {sides}");
            Console.WriteLine($"Side: {side}");
        }

        public override double Area()
        {
            return side * side;
        }
    }

    // Circle class
    public class CircleFigure : GeometricFigure
    {
        private double radius;

        public override void Accept()
        {
            sides = 0;
            Console.Write("Enter radius: ");
            radius = double.Parse(Console.ReadLine());
        }

        public override void Display()
        {
            Console.WriteLine("Circle");
            Console.WriteLine($"Sides: {sides}");
            Console.WriteLine($"Radius: {radius}");
        }

        public override double Area()
        {
            return Math.PI * radius * radius;
        }
    }
}
