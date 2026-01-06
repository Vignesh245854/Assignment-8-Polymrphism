using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape.Model
{
    public enum ShapeType
    {
        Cube,
        Sphere,
        Cylinder,
        Cone
    }

    public class Shape
    {
        // Default volume (Cube with side 10)
        public double Volume()
        {
            return Math.Pow(10, 3);
        }

        // Sphere
        public double Volume(double radius)
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        }

        // Cylinder or Cone
        public double Volume(double radius, double height, ShapeType shape)
        {
            if (shape == ShapeType.Cylinder)
                return Math.PI * Math.Pow(radius, 2) * height;

            if (shape == ShapeType.Cone)
                return (1.0 / 3.0) * Math.PI * Math.Pow(radius, 2) * height;

            return 0;
        }

        // Cube with side length
        public double Volume(int side)
        {
            return Math.Pow(side, 3);
        }
    }
}