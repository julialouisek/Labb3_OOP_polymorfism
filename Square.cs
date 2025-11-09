using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_OOP_polymorfism
{
    internal class Square : Geometry //child class
    {
        public override double Area() //polymorphism: this method overrides this method fromt he parent class
        {
            return Side * Side;
        }

        public double Side { get; set; } = 7;
    }
}

