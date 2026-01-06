using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaOfRectangle.Model
{
    public class Shape
    {
        public virtual double GetArea()
        {
            return 0;
        }
    }

    // Derived class
    public class Rectangle : Shape
    {
        private double x;
        private double y;

        // Default constructor
        public Rectangle()
        {
            x = 0;
            y = 0;
        }

        // Parameterized constructor
        public Rectangle(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // Setter methods
        public void SetX(double x)
        {
            this.x = x;
        }

        public void SetY(double y)
        {
            this.y = y;
        }

        // Getter methods
        public double GetX()
        {
            return x;
        }

        public double GetY()
        {
            return y;
        }

        // Polymorphic method
        public override double GetArea()
        {
            return x * y;
        }
    }
}