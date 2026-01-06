using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LengthSystem.Model
{
    public class Height
    {
        public int Feet { get; set; }
        public int Inches { get; set; }

        // Constructor
        public Height(int feet, int inches)
        {
            Feet = feet;
            Inches = inches;
        }

        // Overloading unary + operator
        public static Height operator +(Height h)
        {
            h.Inches += 1;

            if (h.Inches >= 12)
            {
                h.Inches = 0;
                h.Feet += 1;
            }

            return h;
        }

        // Display method
        public void Display()
        {
            Console.WriteLine($"Height: {Feet} feet {Inches} inches");
        }
    }
}
