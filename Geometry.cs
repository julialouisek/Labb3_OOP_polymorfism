using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_OOP_polymorfism
{
    internal class Geometry //parent class
    {
        public virtual double Area() //virtual method so it can be overridden in child classes
        {
            return 0; 
        }
    }
}
