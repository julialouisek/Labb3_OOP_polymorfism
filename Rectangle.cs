using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_OOP_polymorfism
{
    internal class Rectangle : Geometry //child class
    {
        public override double Area() //polymorphism: this method overrides this method fromt he parent class
        {
            return Height * Width;
        }

        public double Height { get; set; } = 37;
        public double Width { get; set; } = 59;
    }
}
