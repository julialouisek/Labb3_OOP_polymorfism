using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_OOP_polymorfism
{
    internal class Circle : Geometry //child class
    {
        public override double Area() //polymorphism: this method overrides this method fromt he parent class
        {
            return Math.PI * Radius * Radius;
        }

        public double Radius { get; set; } = 4;

    }
}
