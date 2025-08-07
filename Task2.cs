
using System;

namespace Task2_AbstractClasses_Project
{
    // Define an abstract class called Shape with an abstract method GetArea().
    abstract class Shape
    {
        public abstract double GetArea();
    }

    // Create a derived class Circle that implements GetArea() to calculate the area of a circle.
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Create another derived class Rectangle that implements GetArea() to calculate the area of a rectangle.
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // In the Main method, create instances of Circle and Rectangle, and display their areas.
            Circle circle = new Circle(5);
            Rectangle rectangle = new Rectangle(4, 6);

            Console.WriteLine("Demonstrating Abstract Classes and Methods:");
            Console.WriteLine($"Area of Circle with radius {circle.Radius}: {circle.GetArea():F2}");
            Console.WriteLine($"Area of Rectangle with width {rectangle.Width} and height {rectangle.Height}: {rectangle.GetArea():F2}");

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}


