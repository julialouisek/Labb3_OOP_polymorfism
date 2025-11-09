//Julia Kaspersson SUT25
//this program demonsrates polymorphism in C#
//different shapes: circle, square a d rectangle (child class) inherit from a Geometry class (parent class)
//and each overridess the Area-method to calculate its own area
namespace Labb3_OOP_polymorfism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creates shape objects that each inherits from parent class Geometry
            Geometry circle = new Circle();
            Geometry square = new Square();
            Geometry rectangle = new Rectangle();
            
            //stores al shapes in an array for iteration
            Geometry[] shapes = { circle, square, rectangle }; 
            
            //loop through each shape and display its area
            foreach (Geometry shape in shapes)
            {
                //changes text color depending on which shape is being printed
                if (shape is Circle)
                    Console.ForegroundColor = ConsoleColor.Magenta;
                else if (shape is Square)
                    Console.ForegroundColor = ConsoleColor.Cyan;
                else if (shape is Rectangle)
                    Console.ForegroundColor = ConsoleColor.Yellow;

                //polymorphism: even though each variable is of type Geometry, 
                //the correct Area-method runs based on the actual shape (Circle, Square and Rectangle)
                Console.WriteLine($"Area of {shape.GetType().Name}: {shape.Area()}");

                Console.ResetColor(); //resets text color to default
                    
            }

        }
    }
}
            

            



